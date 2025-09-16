import http from "./http";

export async function getBalance(name) {
  const res = await http.get(`/balances/${name}`);
  return res.data;
}

export async function saveBalance(name, amountDelta) {
  const res = await http.post("/balances/save", { name, amountDelta });
  return res.data;
}
