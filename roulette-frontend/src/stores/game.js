import { defineStore } from 'pinia'
import { spinRoulette } from '../api/rouletteApi'
import { calculatePrize } from '../api/prizeApi'
import { getBalance, saveBalance } from '../api/balanceApi'

export const useGameStore = defineStore('game', {
  state: () => ({
    playerName: null,
    playerBalance: 0,
    sessionDelta: 0,
    lastBet: null,
    lastDelta: null,
    lastSpin: null,
    lastPrize: null,
    currentBet: null,
    loading: false,
    error: null,
  }),

  getters: {
    totalBalance(state) {
      return state.playerBalance + state.sessionDelta
    },
  },

  actions: {
    setPlayer(name) {
      this.playerName = name
    },

    setBet(bet) {
      this.currentBet = bet
    },

    resetGame() {
      this.playerName = null
      this.playerBalance = 0
      this.sessionDelta = 0
      this.lastBet = null
      this.lastDelta = null
      this.lastSpin = null
      this.lastPrize = null
      this.currentBet = null
      this.loading = false
      this.error = null
    },

    async loadBalance() {
      if (!this.playerName) return
      this.loading = true
      try {
        const res = await getBalance(this.playerName)
        this.playerBalance = res.balance
        this.sessionDelta = 0
        this.error = null
      } catch (err) {
        this.error = 'Could not load balance'
      } finally {
        this.loading = false
      }
    },

    async saveSession() {
      if (!this.playerName || this.sessionDelta === 0) return
      this.loading = true
      try {
        const res = await saveBalance(this.playerName, this.sessionDelta)
        this.playerBalance = res.balance
        this.sessionDelta = 0
        this.error = null
      } catch (err) {
        this.error = 'Could not save session balance'
      } finally {
        this.loading = false
      }
    },

    async saveDelta(amountDelta) {
      if (!this.playerName || !amountDelta) return
      this.loading = true
      try {
        const res = await saveBalance(this.playerName, amountDelta)
        this.playerBalance = res.balance
        this.error = null
      } catch (err) {
        this.error = 'Could not save manual balance'
      } finally {
        this.loading = false
      }
    },

    async spin() {
      this.loading = true
      try {
        const res = await spinRoulette()
        this.lastSpin = res
        this.error = null
      } catch (err) {
        this.error = 'Error spinning roulette'
      } finally {
        this.loading = false
      }
    },

    async spinAndEvaluate() {
      if (!this.currentBet) {
        this.error = 'Please enter a bet first'
        return
      }

      const betUsed = { ...this.currentBet }
      this.lastBet = betUsed

      await this.spin()
      if (!this.lastSpin) return

      const payload = {
        ...betUsed,
        spinNumber: this.lastSpin.number,
        spinColor: this.lastSpin.color,
        spinParity: this.lastSpin.parity,
      }

      try {
        const res = await calculatePrize(payload)
        this.lastPrize = res

        let delta = 0
        if (res.won) {
          delta = res.prize
        } else {
          delta = -betUsed.betAmount
        }

        this.lastDelta = delta
        this.sessionDelta += delta
        this.currentBet = null
      } catch (err) {
        this.error = 'Error calculating prize'
      } finally {
        this.loading = false
      }
    },
  },
})
