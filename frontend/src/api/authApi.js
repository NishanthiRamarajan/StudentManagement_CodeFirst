import client from './axiosClient';

export const registerUser = (data) => client.post('/auth/register', data);
export const loginUser = (data) => client.post('/auth/login', data);
