import axios from 'axios'

const http = axios.create({
  baseURL: 'https://localhost:44326/api',
  headers: {
    'Content-Type': 'application/json',
  },
})

export default http
