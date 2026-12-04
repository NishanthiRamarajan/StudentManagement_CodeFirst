import { useState } from 'react';

const empty = { name: '', dob: '', email: '', password: '', registerNumber: '', department: '', year: 1 };

export default function StudentForm({ student, onSave, onCancel }) {
  const isEdit = Boolean(student);
  const [form, setForm] = useState(
    isEdit
      ? { ...student, dob: student.dob?.slice(0, 10) }   // "2003-02-11T00:00:00" -> "2003-02-11"
      : empty
  );

  const change = (e) => setForm({ ...form, [e.target.name]: e.target.value });

  const submit = (e) => {
    e.preventDefault();
    onSave({ ...form, year: Number(form.year) });
  };

  return (
    <form onSubmit={submit} className="card card-body mb-3" data-testid="student-form">
      <h5>{isEdit ? 'Edit Student' : 'Add Student'}</h5>
      <div className="row g-2">
        <div className="col-md-4"><input id="s-name" name="name" className="form-control" placeholder="Name" value={form.name} onChange={change} required /></div>
        <div className="col-md-4"><input id="s-dob" name="dob" type="date" className="form-control" value={form.dob} onChange={change} required /></div>
        <div className="col-md-4"><input id="s-email" name="email" type="email" className="form-control" placeholder="Email" value={form.email} onChange={change} required /></div>
        {!isEdit && (
          <div className="col-md-4"><input id="s-password" name="password" type="password" className="form-control" placeholder="Password (min 8)" value={form.password} onChange={change} required minLength={8} /></div>
        )}
        <div className="col-md-4"><input id="s-regno" name="registerNumber" className="form-control" placeholder="Register Number" value={form.registerNumber} onChange={change} required /></div>
        <div className="col-md-4"><input id="s-dept" name="department" className="form-control" placeholder="Department" value={form.department} onChange={change} required /></div>
        <div className="col-md-2"><input id="s-year" name="year" type="number" min="1" max="5" className="form-control" value={form.year} onChange={change} required /></div>
      </div>
      <div className="mt-3">
        <button id="save-student" type="submit" className="btn btn-success me-2">Save</button>
        <button type="button" className="btn btn-secondary" onClick={onCancel}>Cancel</button>
      </div>
    </form>
  );
}
