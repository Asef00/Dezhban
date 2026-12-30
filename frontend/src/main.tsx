import React from 'react';
import { createRoot } from 'react-dom/client';
import './style.css';

const missionApi = import.meta.env.VITE_MISSION_API ?? 'http://localhost:5046';
const personnelApi = import.meta.env.VITE_PERSONNEL_API ?? 'http://localhost:5047';
const notificationApi = import.meta.env.VITE_NOTIFICATION_API ?? 'http://localhost:5048';
type Mission = { id: string; title: string; description?: string | null; destination: string; status: string; startDate: string; endDate: string };
type Person = { id: string; name: string; email: string };
type Notice = { id: string; message: string; eventType: string; occurredAt: string };

function App() {
  const [missions, setMissions] = React.useState<Mission[]>([]);
  const [people, setPeople] = React.useState<Person[]>([]);
  const [notices, setNotices] = React.useState<Notice[]>([]);
  const [error, setError] = React.useState('');
  const refresh = React.useCallback(async () => {
    try {
      const [m, p, n] = await Promise.all([fetch(`${missionApi}/api/missions`), fetch(`${personnelApi}/api/personnel`), fetch(`${notificationApi}/api/notifications`)]);
      if (!m.ok || !p.ok || !n.ok) throw new Error('A service did not respond. Check the API containers.');
      const missionResult = await m.json(); const notificationResult = await n.json();
      setMissions(missionResult.items ?? missionResult); setPeople(await p.json()); setNotices(notificationResult.items ?? []); setError('');
    } catch (e) { setError(e instanceof Error ? e.message : 'Unable to load data.'); }
  }, []);
  React.useEffect(() => { void refresh(); const timer = window.setInterval(() => void refresh(), 5000); return () => window.clearInterval(timer); }, [refresh]);
  async function submit(event: React.FormEvent<HTMLFormElement>, url: string, method: string, body: unknown) { event.preventDefault(); const response = await fetch(url, { method, headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body) }); if (!response.ok) { const result = await response.json().catch(() => ({})); setError(result.detail ?? result.error ?? `Request failed (${response.status}).`); return; } event.currentTarget.reset(); await refresh(); }
  async function saveMission(mission: Mission) { const title = window.prompt('Mission title', mission.title); if (!title) return; const destination = window.prompt('Destination', mission.destination); if (!destination) return; const response = await fetch(`${missionApi}/api/missions/${mission.id}`, { method: 'PUT', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ title, destination, description: mission.description, startDate: mission.startDate, endDate: mission.endDate }) }); if (!response.ok) { setError(`Mission update failed (${response.status}).`); return; } await refresh(); }
  async function changeStatus(id: string, status: string) { const response = await fetch(`${missionApi}/api/missions/${id}/status`, { method: 'PATCH', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ status }) }); if (!response.ok) { const result = await response.json().catch(() => ({})); setError(result.detail ?? `Status change failed (${response.status}).`); await refresh(); return; } await refresh(); }
  return <main><header><div><span className="eyebrow">ORGANIZATIONAL OPERATIONS</span><h1>Dezhban</h1><p>Mission planning, personnel, and activity in one place.</p></div><button className="refresh" onClick={() => void refresh()}>↻ Refresh</button></header>
    {error && <div className="error">{error}</div>}
    <section className="grid"><article className="panel missions"><div className="section-title"><div><span className="eyebrow">OPERATIONS</span><h2>Missions</h2></div><span className="count">{missions.length} total</span></div>
      <form className="form mission-form" onSubmit={e => { const data = new FormData(e.currentTarget); void submit(e, `${missionApi}/api/missions`, 'POST', { title: data.get('title'), destination: data.get('destination'), description: data.get('description') || null, startDate: new Date(String(data.get('start'))).toISOString(), endDate: new Date(String(data.get('end'))).toISOString() }); }}><input name="title" placeholder="Mission title" required/><input name="destination" placeholder="Destination" required/><input name="start" type="date" required/><input name="end" type="date" required/><input name="description" placeholder="Description (optional)"/><button>Create mission</button></form>
      <div className="table-wrap"><table><thead><tr><th>Mission</th><th>Destination</th><th>Dates</th><th>Status</th><th>Manage</th></tr></thead><tbody>{missions.map(m => <tr key={m.id}><td className="strong">{m.title}</td><td>{m.destination}</td><td>{new Date(m.startDate).toLocaleDateString()} – {new Date(m.endDate).toLocaleDateString()}</td><td><span className="badge">{m.status}</span></td><td><button className="text-button" onClick={() => void saveMission(m)}>Edit</button><select aria-label={`Change status for ${m.title}`} value={m.status} onChange={e => void changeStatus(m.id, e.target.value)}><option>Draft</option><option>Pending</option><option>Approved</option><option>InProgress</option><option>Completed</option><option>Cancelled</option></select></td></tr>)}</tbody></table>{missions.length === 0 && <p className="empty">No missions yet. Create one above.</p>}</div>
    </article>
    <article className="panel"><div className="section-title"><div><span className="eyebrow">TEAM</span><h2>Personnel</h2></div><span className="count">{people.length} people</span></div>
      <form className="form person-form" onSubmit={e => { const data = new FormData(e.currentTarget); void submit(e, `${personnelApi}/api/personnel`, 'POST', { name: data.get('name'), email: data.get('email') }); }}><input name="name" placeholder="Full name" required/><input name="email" type="email" placeholder="Email address" required/><button>Add person</button></form>
      <div className="people">{people.map(person => <div className="person" key={person.id}><div className="avatar">{person.name.split(' ').map(x => x[0]).slice(0, 2).join('').toUpperCase()}</div><div><strong>{person.name}</strong><small>{person.email}</small></div><select aria-label={`Assign ${person.name}`} defaultValue="" onChange={async e => { if (!e.target.value) return; const response = await fetch(`${personnelApi}/api/personnel/${person.id}/assignments`, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ missionId: e.target.value }) }); if (!response.ok) setError(`Assignment failed (${response.status}).`); e.target.value = ''; }}><option value="">Assign mission…</option>{missions.map(m => <option key={m.id} value={m.id}>{m.title}</option>)}</select><button className="text-button" onClick={async () => { const name = window.prompt('Personnel name', person.name); if (!name) return; const email = window.prompt('Email address', person.email); if (!email) return; const response = await fetch(`${personnelApi}/api/personnel/${person.id}`, { method: 'PUT', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ name, email }) }); if (!response.ok) setError(`Personnel update failed (${response.status}).`); await refresh(); }}>Edit</button><button className="text-button" onClick={async () => { const response = await fetch(`${personnelApi}/api/personnel/${person.id}`, { method: 'DELETE' }); if (!response.ok) setError(`Delete failed (${response.status}).`); await refresh(); }}>Remove</button></div>)}{people.length === 0 && <p className="empty">Add team members to assign them to missions.</p>}</div>
    </article></section>
    <section className="panel activity"><div className="section-title"><div><span className="eyebrow">LIVE ACTIVITY</span><h2>Notifications</h2></div><span className="live"><i/> Updates every 5 seconds</span></div>{notices.length ? <div className="notices">{notices.map(n => <div className="notice" key={n.id}><div className="notice-icon">↗</div><div><strong>{n.message}</strong><small>{n.eventType} · {new Date(n.occurredAt).toLocaleString()}</small></div></div>)}</div> : <p className="empty">Mission events will appear here after they are processed.</p>}</section>
    <footer>Dezhban · Independent services connected through asynchronous events</footer>
  </main>;
}
createRoot(document.getElementById('root')!).render(<React.StrictMode><App/></React.StrictMode>);
