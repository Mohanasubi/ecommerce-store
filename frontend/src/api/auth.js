import axios from "axios";

const API_URL= "https://localhost:7043/api";

const api = axios.create({
  baseURL: API_URL
})

api.interceptors.request.use(config => {
  const token = localStorage.getItem("token");
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
})

export const loginUser = async (data) => {
  try {
    const response = await api.post(`/Auth/login`, data);
    return response;
  } catch (error) {
    throw error.response?.data || error;
  }
};

export default api;





