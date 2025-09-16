import http from "./http";

export async function calculatePrize(payload) {
  const res = await http.post("/prize", payload);
  return res.data;
}
