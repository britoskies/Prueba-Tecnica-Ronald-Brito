<script setup>
import { useGameStore } from '../stores/game'
import BetForm from '../components/BetForm.vue'
import { getParityByNumber, getColorByNumber } from '@/utils/mappers'

const game = useGameStore()

function spinAndEval() {
  game.spinAndEvaluate()
}
</script>

<template>
  <div class="min-h-screen bg-gray-900 text-gray-100 p-6 flex flex-col md:flex-row gap-6">
    <div class="flex-1 flex flex-col items-center bg-gray-800 rounded-xl p-6 shadow-lg">
      <h1 class="text-3xl font-bold mb-6">Roulette Game</h1>

      <button
        @click="spinAndEval"
        class="cursor-pointer bg-red-600 hover:bg-red-700 text-white font-bold py-2 px-6 rounded-lg shadow-md transition disabled:opacity-50 disabled:cursor-not-allowed"
        :disabled="!game.currentBet"
      >
        Spin
      </button>

      <!-- Spin Result -->
      <div
        v-if="game.lastSpin"
        class="mt-8 w-full max-w-md bg-gray-700 rounded-lg p-4 text-center shadow-md"
      >
        <h3 class="text-lg font-bold mb-3">Spin Result</h3>
        <div class="grid grid-cols-3 gap-4 text-sm font-medium">
          <div class="bg-gray-800 rounded p-3">
            <p class="text-gray-400">Number</p>
            <p class="text-xl font-bold">{{ game.lastSpin.number }}</p>
          </div>
          <div class="bg-gray-800 rounded p-3">
            <p class="text-gray-400">Color</p>
            <p
              :class="{
                'text-red-500 font-bold': game.lastSpin.color === 'red',
                'text-gray-100 font-bold bg-black px-2 rounded': game.lastSpin.color === 'black',
              }"
            >
              {{ game.lastSpin.color }}
            </p>
          </div>
          <div class="bg-gray-800 rounded p-3">
            <p class="text-gray-400">Parity</p>
            <p class="font-bold italic capitalize">{{ game.lastSpin.parity }}</p>
          </div>
        </div>
      </div>

      <!-- Bet Outcome Alert -->
      <div v-if="game.lastPrize" class="mt-6 w-full max-w-md">
        <div
          v-if="game.lastPrize.won"
          class="bg-green-600 text-white font-semibold p-4 rounded-lg shadow text-center"
        >
          You won <span class="font-bold">${{ game.lastDelta }}</span> (bet ${{
            game.lastBet?.betAmount
          }}).
        </div>
        <div v-else class="bg-red-600 text-white font-semibold p-4 rounded-lg shadow text-center">
          You lost <span class="font-bold">${{ Math.abs(game.lastDelta) }}</span> (bet ${{
            game.lastBet?.betAmount
          }}).
        </div>
      </div>

      <div v-if="game.playerName && game.sessionDelta !== 0" class="mt-6 w-full max-w-md">
        <button
          @click="game.saveSession"
          class="w-full cursor-pointer bg-blue-600 hover:bg-blue-700 text-white font-semibold py-2 px-4 rounded-lg shadow transition"
        >
          Save Game
        </button>
      </div>
    </div>

    <!-- Bet Panel -->
    <div
      class="bg-gray-800 rounded-xl p-6 shadow-lg w-full md:w-[320px] lg:w-[360px] xl:w-[400px] mx-auto md:mx-0"
    >
      <h2 class="text-2xl font-bold mb-4">Current Bet</h2>
      <BetForm />

      <!-- Pending Bet -->
      <div v-if="game.currentBet" class="mt-6 bg-gray-700 p-4 rounded-lg shadow-md">
        <h3 class="text-lg font-bold mb-3">Pending Bet</h3>
        <div class="grid grid-cols-2 gap-4 text-sm font-medium">
          <div class="bg-gray-800 rounded p-3">
            <p class="text-gray-400">Amount</p>
            <p class="font-bold">${{ game.currentBet.betAmount }}</p>
          </div>
          <div v-if="game.currentBet.color" class="bg-gray-800 rounded p-3">
            <p class="text-gray-400">Color</p>
            <p class="font-bold capitalize">{{ getColorByNumber(game.currentBet.color) }}</p>
          </div>
          <div v-if="game.currentBet.parity" class="bg-gray-800 rounded p-3">
            <p class="text-gray-400">Parity</p>
            <p class="font-bold capitalize">{{ getParityByNumber(game.currentBet.parity) }}</p>
          </div>
          <div v-if="game.currentBet.number !== null" class="bg-gray-800 rounded p-3">
            <p class="text-gray-400">Number</p>
            <p class="font-bold">{{ game.currentBet.number }}</p>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
