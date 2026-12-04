import client from './axiosClient';

export const getStudents = () => client.get('/students');
export const createStudent = (data) => client.post('/students', data);
export const updateStudent = (id, data) => client.put(`/students/${id}`, data);
export const deleteStudent = (id) => client.delete(`/students/${id}`);
