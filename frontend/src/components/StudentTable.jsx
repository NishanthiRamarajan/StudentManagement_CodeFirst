// Role-based UI: only Teachers see the Actions column
export default function StudentTable({ students, role, onEdit, onDelete }) {
  const isTeacher = role === 'Teacher';

  return (
    <table className="table table-striped" data-testid="student-table">
      <thead>
        <tr>
          <th>Name</th><th>Email</th><th>Register No.</th>
          <th>Department</th><th>Year</th>
          {isTeacher && <th>Actions</th>}
        </tr>
      </thead>
      <tbody>
        {students.length === 0 && (
          <tr><td colSpan={isTeacher ? 6 : 5}>No students found.</td></tr>
        )}
        {students.map((s) => (
          <tr key={s.studentId} data-testid="student-row">
            <td>{s.name}</td>
            <td>{s.email}</td>
            <td>{s.registerNumber}</td>
            <td>{s.department}</td>
            <td>{s.year}</td>
            {isTeacher && (
              <td>
                <button className="btn btn-sm btn-primary me-2 edit-button" onClick={() => onEdit(s)}>Edit</button>
                <button className="btn btn-sm btn-danger delete-button" onClick={() => onDelete(s)}>Delete</button>
              </td>
            )}
          </tr>
        ))}
      </tbody>
    </table>
  );
}
