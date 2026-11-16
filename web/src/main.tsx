import { StrictMode, useEffect, useState } from 'react';
import { createRoot } from 'react-dom/client';
import './style.css';
type Status = { application: string; milestone: string; status: string; database: string; schema: string };
function App() {
  const [status, setStatus] = useState<Status | null>(null);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(true);
  const [attempt, setAttempt] = useState(0);
  useEffect(() => {
    let active = true;
    const controller = new AbortController();
    setLoading(true); setError(''); setStatus(null);
    const timeout = setTimeout(() => controller.abort(), 8000);
    fetch('/api/v1/status', {signal:controller.signal})
      .then(async response => {
        if (response.status !== 200 && response.status !== 503) throw new Error('Unexpected API response');
        const data: Status = await response.json();
        if (data.application !== 'PaikariFlow') throw new Error('Invalid API response');
        if (active) setStatus(data);
      }).catch(() => { if (active) setError('Cannot reach the API. Start the backend on port 5080, then retry.'); })
      .finally(() => { clearTimeout(timeout); if (active) setLoading(false); });
    return () => { active = false; clearTimeout(timeout); controller.abort(); };
  }, [attempt]);
  return <main><header><span className="brand">PaikariFlow<span className="dot">.</span></span><span className="badge">Milestone 01</span></header>
    <section className="intro"><p className="eyebrow">THE FOUNDATION</p><h1>Every trade starts<br/>with a reliable system.</h1><p className="muted">Inventory, sales and distribution for growing wholesale businesses.</p></section>
    <section className="panel" aria-live="polite"><div className="panel-head"><h2>Connection check</h2><button disabled={loading} onClick={() => setAttempt(value => value + 1)}>{loading ? 'Checking…' : 'Check again'}</button></div>
    {error ? <p role="alert" className="warning">{error}</p> : loading ? <p>Connecting to the application…</p> : status && <><div className="grid"><article><span>Backend API</span><strong>Connected</strong></article><article><span>PostgreSQL</span><strong>{status.database}</strong></article><article><span>Database schema</span><strong>{status.schema}</strong></article></div><p className={status.status === 'ready' ? 'success' : 'warning'}>{status.status === 'ready' ? 'Foundation connected. Ready for the next milestone.' : 'API is running. Start PostgreSQL and apply the migration to complete this check.'}</p></>}
    </section><footer>Next milestone: organizations, identity and permissions.<br/>Business modules are not implemented yet.</footer></main>;
}
createRoot(document.getElementById('root')!).render(<StrictMode><App/></StrictMode>);
