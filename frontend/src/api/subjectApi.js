import client from './axiosClient';

export const getSubjects = () => client.get('/subjects');
export const createSubject = (data) => client.post('/subjects', data);
export const updateSubject = (id, data) => client.put(`/subjects/${id}`, data);
export const deleteSubject = (id) => client.delete(`/subjects/${id}`);
