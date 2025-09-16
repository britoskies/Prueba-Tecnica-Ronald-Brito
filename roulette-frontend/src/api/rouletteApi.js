import http from './http'

export async function spinRoulette() {
  const res = await http.get('/roulette/spin')
  return res.data
}
