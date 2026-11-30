import { useState } from "react";
import type { FormEvent } from "react";
import type { User } from "../types/auth";
import { login } from "../services/authService";

interface LoginPageProps {
  onLogin: (user: User) => void;
}

export default function LoginPage({ onLogin }: LoginPageProps) {
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError("");

    try {
      const user = await login({ username, password });
      onLogin(user);
    } catch {
      setError("Login failed. Check your credentials.");
    }
  }

  return (
    <main className="login-page">
      <section className="login-visual">
        <div className="brand-mark brand-mark-light"><span className="brand-icon">H</span><span><strong>Harbor House</strong><small>Staff portal</small></span></div>
        <div className="login-visual-copy"><p className="eyebrow">Welcome back</p><h1>Everything you need to run a memorable stay.</h1><p>Manage rooms, bookings and availability with clarity.</p></div>
      </section>
      <section className="login-panel"><div className="login-card">
        <p className="eyebrow">Staff access</p><h2>Sign in to your workspace</h2><p className="muted-copy">Use your assigned hotel credentials to continue.</p>
      <form className="stack-form" onSubmit={handleSubmit}>
        <label>Username<input
          type="text"
          placeholder="Enter your username"
          value={username}
          onChange={(e) => setUsername(e.target.value)}
          autoComplete="username"
          required
        /></label>
        <label>Password<input
          type="password"
          placeholder="Enter your password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          autoComplete="current-password"
          required
        /></label>
        {error && <p className="error-message" role="alert">{error}</p>}
        <button className="button button-primary button-full" type="submit">Sign in</button>
      </form>
      </div></section>
    </main>
  );
}
