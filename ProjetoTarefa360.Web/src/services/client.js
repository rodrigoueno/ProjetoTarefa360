import axios from "axios";

export const HTTPClient = axios.create({
    baseURL: "https://localhost:7261",
    headers: {
        "acess-control-allow-origin": "*",
        "acess-control-allow-headers": "*",
        "acess-control-allow-methods": "GET, POST, PUT, DELETE, OPTIONS, PATCH",
        "Content-Type": "application/json;charset=UTF-8"
    }
});