<script setup>
import { ref } from 'vue'
import { useGameStore } from '../stores/game'

const game = useGameStore()

const inputName = ref('')
const amountDelta = ref(0)

function setPlayer() {
  if (!inputName.value) {
    alert('Please enter a name')
    return
  }
  game.setPlayer(inputName.value)
  game.loadBalance()
}

function saveBalance() {
  if (!game.playerName) {
    alert('Please set a player first')
    return
  }
  game.saveDelta(amountDelta.value)
  amountDelta.value = 0
}
</script>

<template>
  <div class="bg-gray-700 rounded-lg p-6 shadow-md space-y-6 max-w-md w-full">
    <h2 class="text-xl font-bold mb-2 text-center">Player Info</h2>

    <div>
      <label class="block text-sm font-medium mb-1">Player Name</label>
      <input
        v-model="inputName"
        placeholder="Ex: Adrian"
        class="w-full p-2 rounded bg-gray-800 border border-gray-600 focus:border-blue-500 focus:ring-1 focus:ring-blue-500 outline-none"
      />
      <button
        @click="setPlayer"
        class="mt-3 w-full cursor-pointer bg-blue-600 hover:bg-blue-700 text-white font-semibold py-2 px-4 rounded-lg shadow transition"
      >
        Load Balance
      </button>
    </div>

    <div
      v-if="game.playerName"
      class="bg-gray-800 p-4 rounded-lg shadow-md border border-gray-600 text-center"
    >
      <p class="text-lg font-bold mb-2">{{ game.playerName }}</p>
      <div class="bg-gray-900 rounded-lg py-2 px-4 inline-block">
        <span class="text-sm text-gray-400">Total Balance</span>
        <p class="text-2xl font-extrabold text-yellow-400">${{ game.playerBalance }}</p>
      </div>
    </div>

    <div v-if="game.playerName">
      <label class="block text-sm font-medium mb-1">Amount to Save (+/-)</label>
      <input
        type="number"
        v-model.number="amountDelta"
        class="w-full p-2 rounded bg-gray-800 border border-gray-600 focus:border-green-500 focus:ring-1 focus:ring-green-500 outline-none"
      />

      <div class="flex gap-3 mt-4">
        <button
          @click="saveBalance"
          class="flex-1 cursor-pointer bg-green-600 hover:bg-green-700 text-white font-semibold py-2 px-4 rounded-lg shadow transition"
        >
          Save Balance
        </button>
        <button
          @click="game.resetGame"
          class="flex-1 cursor-pointer bg-red-600 hover:bg-red-700 text-white font-semibold py-2 px-4 rounded-lg shadow transition"
        >
          End Session
        </button>
      </div>
    </div>

    <!-- Error -->
    <p v-if="game.error" class="text-red-400 font-semibold mt-2 text-center">
      {{ game.error }}
    </p>
  </div>
</template>
