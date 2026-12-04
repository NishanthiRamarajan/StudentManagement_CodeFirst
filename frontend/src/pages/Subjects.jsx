import { useEffect, useState } from 'react';
import { useAuth } from '../auth/AuthContext';
import { getSubjects, createSubject, updateSubject, deleteSubject } from '../api/subjectApi';
import { getErrorMessage } from '../api/errorHelper';

const empty = { subjectCode: '', subjectName: '', department: '', semester: 1 };

export default function Subjects() {
  const { user } = useAuth();
  const isTeacher = user.role === 'Teacher';

  const [subjects, setSubjects] = useState([]);
  const [form, setForm] = useState(empty);
  const [editingId, setEditingId] = useState(null);
  const [error, setError] = useState('');

  const load = async () => {
    try {
      const { data } = await getSubjects();
      setSubjects(data);
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  useEffect(() => { load(); }, []);

  const change = (e) => setForm({ ...form, [e.target.name]: e.target.value });

  const submit = async (e) => {
    e.preventDefault();
    setError('');
    const payload = { ...form, semester: Number(form.semester) };
    try {
      if (editingId) await updateSubject(editingId, payload);
      else await createSubject(payload);
      setForm(empty);
      setEditingId(null);
      await load();
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  const startEdit = (s) => {
    setEditingId(s.subjectId);
    setForm({ subjectCode: s.subjectCode, subjectName: s.subjectName, department: s.department, semester: s.semester });
  };

  const remove = async (s) => {
    if (!window.confirm(`Delete ${s.subjectName}?`)) return;
    setError('');
    try {
      await deleteSubject(s.subjectId);
      await load();
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  return (
    <div className="container mt-4">
      <h3>Subjects</h3>
      {error && <div className="alert alert-danger" role="alert">{error}</div>}

      {isTeacher && (
        <form onSubmit={submit} className="card card-body mb-3">
          <h5>{editingId ? 'Edit Subject' : 'Add Subject'}</h5>
          <div className="row g-2">
            <div className="col-md-2"><input id="sub-code" name="subjectCode" className="form-control" placeholder="Code" value={form.subjectCode} onChange={change} required /></div>
            <div className="col-md-4"><input id="sub-name" name="subjectName" className="form-control" placeholder="Subject name" value={form.subjectName} onChange={change} required /></div>
            <div className="col-md-4"><input id="sub-dept" name="department" className="form-control" placeholder="Department" value={form.department} onChange={change} required /></div>
            <div className="col-md-2"><input id="sub-sem" name="semester" type="number" min="1" max="8" className="form-control" value={form.semester} onChange={change} required /></div>
          </div>
          <div className="mt-3">
            <button id="save-subject" type="submit" className="btn btn-success me-2">Save</button>
            {editingId && <button type="button" className="btn btn-secondary" onClick={() => { setEditingId(null); setForm(empty); }}>Cancel</button>}
          </div>
        </form>
      )}

      <table className="table table-striped" data-testid="subject-table">
        <thead>
          <tr><th>Code</th><th>Name</th><th>Department</th><th>Semester</th>{isTeacher && <th>Actions</th>}</tr>
        </thead>
        <tbody>
          {subjects.map((s) => (
            <tr key={s.subjectId}>
              <td>{s.subjectCode}</td><td>{s.subjectName}</td><td>{s.department}</td><td>{s.semester}</td>
              {isTeacher && (
                <td>
                  <button className="btn btn-sm btn-primary me-2" onClick={() => startEdit(s)}>Edit</button>
                  <button className="btn btn-sm btn-danger" onClick={() => remove(s)}>Delete</button>
                </td>
              )}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
