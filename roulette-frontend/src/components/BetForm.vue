<script setup>
import { ref } from 'vue'
import { useGameStore } from '../stores/game'
import { normalizeBetPayload } from '@/utils/mappers'

const game = useGameStore()

const betAmount = ref(100)
const betKind = ref('color')
const selectedColor = ref('red')
const selectedParity = ref('even')
const selectedNumber = ref(null)

function prepareBet() {
  const payload = normalizeBetPayload(
    {
      betKind: betKind.value,
      betAmount: betAmount.value,
      selectedNumber: selectedNumber.value,
      selectedColor: selectedColor.value,
      selectedParity: selectedParity.value,
    },
    { number: null, color: null, parity: null }, // to wait for spin
  )

  game.setBet(payload)
}
</script>

<template>
  <form @submit.prevent="prepareBet" class="bg-gray-700 rounded-lg p-6 shadow-md space-y-4">
    <div>
      <label class="block text-sm font-medium mb-1">Amount</label>
      <input
        type="number"
        v-model="betAmount"
        min="1"
        class="w-full p-2 rounded bg-gray-800 border border-gray-600 focus:border-red-500 focus:ring-1 focus:ring-red-500 outline-none"
      />
    </div>

    <div>
      <label class="block text-sm font-medium mb-1">Bet Kind</label>
      <select
        v-model="betKind"
        class="w-full p-2 rounded bg-gray-800 border border-gray-600 focus:border-red-500 focus:ring-1 focus:ring-red-500 outline-none"
      >
        <option value="color">Only color</option>
        <option value="parityAndColor">Parity & Color</option>
        <option value="numberAndColor">Number & Color</option>
      </select>
    </div>

    <div v-if="betKind === 'color' || betKind === 'parityAndColor' || betKind === 'numberAndColor'">
      <label class="block text-sm font-medium mb-1">Color</label>
      <select
        v-model="selectedColor"
        class="w-full p-2 rounded bg-gray-800 border border-gray-600 focus:border-red-500 focus:ring-1 focus:ring-red-500 outline-none"
      >
        <option value="red">Red</option>
        <option value="black">Black</option>
      </select>
    </div>

    <div v-if="betKind === 'parityAndColor'">
      <label class="block text-sm font-medium mb-1">Parity</label>
      <select
        v-model="selectedParity"
        class="w-full p-2 rounded bg-gray-800 border border-gray-600 focus:border-red-500 focus:ring-1 focus:ring-red-500 outline-none"
      >
        <option value="even">Even</option>
        <option value="odd">Odd</option>
      </select>
    </div>

    <div v-if="betKind === 'numberAndColor'">
      <label class="block text-sm font-medium mb-1">Number (0-36)</label>
      <input
        type="number"
        v-model="selectedNumber"
        min="0"
        max="36"
        class="w-full p-2 rounded bg-gray-800 border border-gray-600 focus:border-red-500 focus:ring-1 focus:ring-red-500 outline-none"
      />
    </div>

    <button
      type="submit"
      class="cursor-pointer w-full bg-blue-600 hover:bg-blue-700 text-white font-bold py-2 px-4 rounded-lg shadow-md transition"
    >
      Place Bet
    </button>
  </form>
</template>
