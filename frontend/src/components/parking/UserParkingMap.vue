<template>
  <v-container>
    <div class="text-center my-4">
      <h1 class="text-h4 font-weight-bold">AUK Parking System</h1>
      <p class="subtitle-1">Real-time parking availability</p>
    </div>

    <div class="d-flex justify-center my-4">
      <div class="mx-4 text-center">
        <div class="text-h5 green--text">{{ freeCount }}</div>
        <div>Available</div>
      </div>
      <div class="mx-4 text-center">
        <div class="text-h5 red--text">{{ occupiedCount }}</div>
        <div>Occupied</div>
      </div>
    </div>

    <ParkingGrid
        :spaces="spaces"
        :onSpaceClick="handleSpaceClick"
    />

    <v-btn
        fab
        color="black"
        dark
        class="position-fixed bottom-4 right-4"
        @click="navigateAdmin"
    >
      <v-icon>mdi-shield-alert</v-icon>
    </v-btn>
  </v-container>
</template>

<script setup>
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import ParkingGrid from '@/components/parking/ParkingGrid.vue'

const props = defineProps({
  spaces: { type: Array, required: true }
})

const router = useRouter()

const freeCount = computed(() => props.spaces.filter(s => s.status === 'free').length)
const occupiedCount = computed(() => props.spaces.filter(s => s.status === 'occupied').length)

function handleSpaceClick(id) {
  console.log('Clicked space:', id)
}

function navigateAdmin() {
  router.push('/admin')
}
</script>