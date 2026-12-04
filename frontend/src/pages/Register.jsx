import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { registerUser } from '../api/authApi';
import { getErrorMessage } from '../api/errorHelper';

export default function Register() {
  const navigate = useNavigate();
  const [form, setForm] = useState({ name: '', dob: '', designation: 'Student', email: '', password: '' });
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  const change = (e) => setForm({ ...form, [e.target.name]: e.target.value });

  const submit = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    try {
      await registerUser(form);
      setSuccess('Registration successful! Redirecting to login...');
      setTimeout(() => navigate('/login'), 1200);
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  return (
    <div className="container mt-5" style={{ maxWidth: 480 }}>
      <h3>Register</h3>
      {error && <div className="alert alert-danger" role="alert">{error}</div>}
      {success && <div className="alert alert-success" role="status">{success}</div>}
      <form onSubmit={submit}>
        <input id="reg-name" name="name" className="form-control mb-2" placeholder="Name" value={form.name} onChange={change} required />
        <input id="reg-dob" name="dob" type="date" className="form-control mb-2" value={form.dob} onChange={change} required />
        <select id="reg-designation" name="designation" className="form-select mb-2" value={form.designation} onChange={change}>
          <option value="Student">Student</option>
          <option value="Teacher">Teacher</option>
        </select>
        <input id="reg-email" name="email" type="email" className="form-control mb-2" placeholder="Email" value={form.email} onChange={change} required />
        <input id="reg-password" name="password" type="password" className="form-control mb-3" placeholder="Password (min 8)" value={form.password} onChange={change} required minLength={8} />
        <button id="register-button" type="submit" className="btn btn-primary w-100">Register</button>
      </form>
      <p className="mt-3">Already registered? <Link to="/login">Login</Link></p>
    </div>
  );
}
