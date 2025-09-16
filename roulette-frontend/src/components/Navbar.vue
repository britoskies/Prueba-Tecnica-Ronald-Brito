<script setup>
import { ref } from 'vue'
import { useGameStore } from '../stores/game'

const game = useGameStore()
const isOpen = ref(false)
</script>

<template>
  <header class="bg-gray-800 text-gray-100 shadow-md">
    <div class="max-w-7xl mx-auto px-6 py-4 flex items-center justify-between">
      <div class="text-2xl font-bold tracking-wide text-red-500">Roulette Game</div>

      <!-- Hamburger Icon -->
      <button
        @click="isOpen = !isOpen"
        class="md:hidden text-gray-200 hover:text-white focus:outline-none"
      >
        <svg
          xmlns="http://www.w3.org/2000/svg"
          class="h-6 w-6"
          fill="none"
          viewBox="0 0 24 24"
          stroke="currentColor"
        >
          <path
            stroke-linecap="round"
            stroke-linejoin="round"
            stroke-width="2"
            d="M4 6h16M4 12h16M4 18h16"
          />
        </svg>
      </button>

      <!-- Links desktop -->
      <nav class="hidden md:flex space-x-6">
        <router-link
          to="/game"
          class="hover:text-red-400 transition font-medium"
          active-class="text-red-500"
        >
          Game
        </router-link>
        <router-link
          to="/player"
          class="hover:text-red-400 transition font-medium"
          active-class="text-red-500"
        >
          Player
        </router-link>
      </nav>

      <!-- Player info desktop -->
      <div v-if="game.playerName" class="hidden md:flex items-center space-x-4">
        <span class="flex items-center space-x-1 font-semibold">
          <svg
            xmlns="http://www.w3.org/2000/svg"
            class="h-5 w-5 text-gray-300"
            fill="none"
            viewBox="0 0 24 24"
            stroke="currentColor"
          >
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M5.121 17.804A11.955 11.955 0 0112 15c2.485 0 4.779.755 6.879 2.048M15 11a3 3 0 11-6 0 3 3 0 016 0z"
            />
          </svg>
          <span>{{ game.playerName }}</span>
        </span>

        <span
          class="flex items-center space-x-1 bg-gray-700 px-3 py-1 rounded-full text-sm font-bold"
          :class="{
            'text-green-400': game.sessionDelta > 0,
            'text-red-400': game.sessionDelta < 0,
            'text-gray-300': game.sessionDelta === 0,
          }"
        >
          <!-- Money Icon -->
          <svg
            xmlns="http://www.w3.org/2000/svg"
            class="h-4 w-4 text-yellow-400"
            fill="currentColor"
            viewBox="0 0 20 20"
          >
            <path
              d="M10 18c4.418 0 8-3.582 8-8s-3.582-8-8-8-8 3.582-8 8 3.582 8 8 8zm-.75-12h1.5v1.086c.52.146.99.416 1.342.808.353.393.558.91.558 1.454 0 .934-.648 1.67-1.5 1.908V12h-1.5v-1.744c-.852-.238-1.5-.974-1.5-1.908 0-.544.205-1.061.558-1.454a2.257 2.257 0 011.342-.808V6z"
            />
          </svg>
          <span> {{ game.sessionDelta >= 0 ? '+' : '' }}${{ game.sessionDelta }} </span>
        </span>
      </div>
    </div>

    <!-- Links mobile -->
    <div v-if="isOpen" class="md:hidden bg-gray-700 px-6 py-4 space-y-3">
      <router-link
        to="/game"
        class="block hover:text-red-400 transition font-medium"
        active-class="text-red-500"
        @click="isOpen = false"
      >
        Game
      </router-link>
      <router-link
        to="/player"
        class="block hover:text-red-400 transition font-medium"
        active-class="text-red-500"
        @click="isOpen = false"
      >
        Player
      </router-link>

      <div v-if="game.playerName" class="mt-4 space-y-2">
        <div class="flex items-center space-x-2 font-semibold">
          <!-- User Icon -->
          <svg
            xmlns="http://www.w3.org/2000/svg"
            class="h-5 w-5 text-gray-300"
            fill="none"
            viewBox="0 0 24 24"
            stroke="currentColor"
          >
            <path
              stroke-linecap="round"
              stroke-linejoin="round"
              stroke-width="2"
              d="M5.121 17.804A11.955 11.955 0 0112 15c2.485 0 4.779.755 6.879 2.048M15 11a3 3 0 11-6 0 3 3 0 016 0z"
            />
          </svg>
          <span>{{ game.playerName }}</span>
        </div>

        <div
          class="flex items-center space-x-2 bg-gray-800 px-3 py-1 rounded-full text-sm font-bold"
          :class="{
            'text-green-400': game.sessionDelta > 0,
            'text-red-400': game.sessionDelta < 0,
            'text-gray-300': game.sessionDelta === 0,
          }"
        >
          <!-- Money Icon -->
          <svg
            xmlns="http://www.w3.org/2000/svg"
            class="h-4 w-4 text-yellow-400"
            fill="currentColor"
            viewBox="0 0 20 20"
          >
            <path
              d="M10 18c4.418 0 8-3.582 8-8s-3.582-8-8-8-8 3.582-8 8 3.582 8 8 8zm-.75-12h1.5v1.086c.52.146.99.416 1.342.808.353.393.558.91.558 1.454 0 .934-.648 1.67-1.5 1.908V12h-1.5v-1.744c-.852-.238-1.5-.974-1.5-1.908 0-.544.205-1.061.558-1.454a2.257 2.257 0 011.342-.808V6z"
            />
          </svg>
          <span> {{ game.sessionDelta >= 0 ? '+' : '' }}${{ game.sessionDelta }} </span>
        </div>
      </div>
    </div>
  </header>
</template>
