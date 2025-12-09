import axios from 'axios';
import { config } from '../config';
import { getValidationErrors } from '../utils/validationErrorParser';

const api = axios.create({
    baseURL: config.api.url,
    headers: {
        'Content-Type': 'application/json',
    },
});

api.interceptors.response.use(
    (response) => response,
    (error) => {
        const validationMessage = getValidationErrors(error);
        if (validationMessage) {
            (error as any).validationMessage = validationMessage;
        }
        return Promise.reject(error);
    }
);

export default api;
