import { useEffect, useState } from 'react';
import { useAuth } from '../auth/AuthContext';
import { getStudents, createStudent, updateStudent, deleteStudent } from '../api/studentApi';
import { getErrorMessage } from '../api/errorHelper';
import StudentTable from '../components/StudentTable';
import StudentForm from '../components/StudentForm';

export default function Students() {
  const { user } = useAuth();
  const isTeacher = user.role === 'Teacher';

  const [students, setStudents] = useState([]);
  const [editing, setEditing] = useState(null);   // student being edited
  const [showForm, setShowForm] = useState(false);
  const [error, setError] = useState('');

  const load = async () => {
    try {
      const { data } = await getStudents();
      setStudents(data);
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  useEffect(() => { load(); }, []);

  const handleSave = async (form) => {
    setError('');
    try {
      if (editing) await updateStudent(editing.studentId, form);
      else await createStudent(form);
      setShowForm(false);
      setEditing(null);
      await load();
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  const handleDelete = async (student) => {
    if (!window.confirm(`Delete ${student.name}?`)) return;
    setError('');
    try {
      await deleteStudent(student.studentId);
      await load();
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  return (
    <div className="container mt-4">
      <div className="d-flex justify-content-between align-items-center mb-3">
        <h3>Students</h3>
        {isTeacher && (
          <button id="add-student" className="btn btn-success" onClick={() => { setEditing(null); setShowForm(true); }}>
            + Add Student
          </button>
        )}
      </div>

      {error && <div className="alert alert-danger" role="alert">{error}</div>}

      {isTeacher && showForm && (
        <StudentForm
          key={editing ? editing.studentId : 'new'}
          student={editing}
          onSave={handleSave}
          onCancel={() => { setShowForm(false); setEditing(null); }}
        />
      )}

      <StudentTable
        students={students}
        role={user.role}
        onEdit={(s) => { setEditing(s); setShowForm(true); }}
        onDelete={handleDelete}
      />
    </div>
  );
}
