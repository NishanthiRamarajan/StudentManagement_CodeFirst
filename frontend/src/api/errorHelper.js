// Turns any API error into one readable string
export function getErrorMessage(error) {
  const data = error.response?.data;
  if (data?.message) return data.message;                                   // our { message } errors
  if (data?.errors) return Object.values(data.errors).flat().join(' ');     // validation errors (400)
  if (error.response?.status === 403) return 'You do not have permission to do this.';
  if (!error.response) return 'Cannot reach the server. Is the API running?';
  return 'Something went wrong.';
}
