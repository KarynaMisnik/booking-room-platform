import type { User } from "./types/auth";
import LoginPage from "./pages/LoginPage";
import { useState, useEffect } from "react";
import { logout, getCurrentUser } from "./services/authService";
import RoomManagementPage from "./pages/RoomManagementPage";
import BookingManagementPage from "./pages/BookingManagementPage";
import RoomBlockManagementPage from "./pages/RoomBlockManagementPage";

function App() {
  const [user, setUser] = useState<User | null>(null);
  const [loading, setLoading] = useState(true);

  async function handleLogout() {
    try {
      await logout();
      setUser(null);
    } catch {
      alert("Logout failed");
    }
  }

  useEffect(() => {
    async function restoreSession() {
      try {
        const currentUser = await getCurrentUser();
        setUser(currentUser);
      } catch (error) {
        console.error("Failed to restore session", error);
      } finally {
        setLoading(false);
      }
    }

    restoreSession();
  }, []);

  if (loading) {
    return <div className="page-state">Loading dashboard...</div>;
  }

  if (!user) {
    return <LoginPage onLogin={setUser} />;
  }

  return (
    <div className="app-shell">
      <header className="topbar">
        <div className="brand-mark">
          <span className="brand-icon">H</span>
          <span><strong>Harbor House</strong><small>Staff portal</small></span>
        </div>
        <div className="account-area">
          <div className="account-copy"><span>Signed in as</span><strong>{user.username}</strong></div>
          <span className="role-badge">{user.role}</span>
          <button className="button button-ghost" onClick={handleLogout}>Log out</button>
        </div>
      </header>
      <main className="dashboard-content">
        <div className="page-intro">
          <div><p className="eyebrow">Operations overview</p><h1>Good to see you, {user.username}</h1><p className="intro-copy">Keep the hotel experience running smoothly from one place.</p></div>
          <span className="role-badge role-badge-large">{user.role} access</span>
        </div>

      {user.role === "Admin" && <RoomManagementPage />}

        {user.role === "Manager" && (
        <div className="manager-grid">
          <BookingManagementPage />
          <RoomBlockManagementPage />
        </div>
      )}
      </main>
    </div>
  );
}

export default App;
