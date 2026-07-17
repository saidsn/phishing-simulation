import { FormEvent, useCallback, useEffect, useState } from 'react';
import { createAttempt, listAttempts, subscribeToAttempts } from '../api/attempts';
import { toErrorMessage } from '../api/client';
import { useAuth } from '../auth/AuthContext';
import type { Attempt } from '../types';

export function DashboardPage() {
  const { user, signOut } = useAuth();
  const [attempts, setAttempts] = useState<Attempt[]>([]);
  const [targetEmail, setTargetEmail] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [formError, setFormError] = useState<string | null>(null);
  const [listError, setListError] = useState<string | null>(null);

  const refresh = useCallback(async () => {
    try {
      setAttempts(await listAttempts());
      setListError(null);
    } catch (err) {
      setListError(toErrorMessage(err, 'Could not load attempts'));
    }
  }, []);

  const upsertAttempt = useCallback((incoming: Attempt) => {
    setAttempts((prev) => {
      const index = prev.findIndex((a) => a.id === incoming.id);
      if (index === -1) {
        return [incoming, ...prev];
      }
      const next = [...prev];
      next[index] = incoming;
      return next;
    });
  }, []);

  useEffect(() => {
    refresh();
    const controller = new AbortController();
    subscribeToAttempts({ onAttempt: upsertAttempt, onOpen: refresh }, controller.signal);
    return () => controller.abort();
  }, [refresh, upsertAttempt]);

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    setFormError(null);
    setSubmitting(true);
    try {
      const attempt = await createAttempt(targetEmail);
      upsertAttempt(attempt);
      setTargetEmail('');
    } catch (err) {
      setFormError(toErrorMessage(err, 'Could not start attempt'));
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div className="dashboard">
      <header className="topbar">
        <div>
          <h1>Phishing Simulation</h1>
          <p className="muted">Signed in as {user?.email}</p>
        </div>
        <button className="secondary" onClick={signOut}>
          Sign out
        </button>
      </header>

      <section className="panel">
        <h2>Start a new attempt</h2>
        <form className="inline-form" onSubmit={handleSubmit}>
          <input
            type="email"
            placeholder="target@example.com"
            value={targetEmail}
            onChange={(e) => setTargetEmail(e.target.value)}
            required
          />
          <button type="submit" disabled={submitting}>
            {submitting ? 'Sending…' : 'Send phishing email'}
          </button>
        </form>
        {formError && <p className="error">{formError}</p>}
      </section>

      <section className="panel">
        <div className="panel-head">
          <h2>Attempts</h2>
          <button className="secondary" onClick={refresh}>
            Refresh
          </button>
        </div>
        {listError && <p className="error">{listError}</p>}
        {attempts.length === 0 ? (
          <p className="muted">No attempts yet. Send one above to get started.</p>
        ) : (
          <table>
            <thead>
              <tr>
                <th>Recipient</th>
                <th>Status</th>
                <th>Clicked</th>
                <th>Created</th>
              </tr>
            </thead>
            <tbody>
              {attempts.map((attempt) => (
                <tr key={attempt.id}>
                  <td>{attempt.targetEmail}</td>
                  <td>
                    <span className={`badge badge-${attempt.status}`}>{attempt.status}</span>
                  </td>
                  <td>{attempt.clicked ? 'Yes' : 'No'}</td>
                  <td>{new Date(attempt.createdAt).toLocaleString()}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </section>
    </div>
  );
}
