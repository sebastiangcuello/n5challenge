export const getValidationErrors = (error: any): string | null => {
    if (error.response?.data) {
        const data = error.response.data;
        const errors = data.errors || data.Errors;
        if (errors) {
            const errorList = Object.values(errors).flat() as string[];
            if (errorList.length > 0) {
                var validationErrorMessage = errorList.map(e => `• ${e}`).join('\n');
                return validationErrorMessage;
            }
        }
    }
    return null;
};
