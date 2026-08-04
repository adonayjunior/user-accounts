import { useAuth } from "../auth/AuthContext";

export function ProfilePage() {
  const { user, logout } = useAuth();

  if (!user) return null; // ProtectedRoute guarantees this won't render without a user

  return (
    <div className="profile">
      <h1>Welcome, {user.fullName}</h1>
      <dl>
        <dt>Email</dt>
        <dd>{user.email}</dd>
        <dt>Member since</dt>
        <dd>{new Date(user.createdAtUtc).toLocaleDateString()}</dd>
      </dl>
      <button onClick={logout}>Log out</button>
    </div>
  );
}
