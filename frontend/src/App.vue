<script setup lang="ts">
import { ref, onMounted, computed } from 'vue';
import { ApiClient } from './api/generated'; // Use your generated types
import ParkingGrid from './components/parking/ParkingGrid.vue';
import axios from 'axios';

const api = new ApiClient(
    import.meta.env.VITE_API_BASE_URL || 'http://localhost:5102',
    axios
);

//  use the inferred type from your API!!
// If your generated file has a 'ParkingSpotDto', use that. 
// Otherwise, we'll let the ref hold the result of the parse.
const parks = ref<any[]>([]);

onMounted(async () => {
  try {
    const response = await api.getAllParkingSpots();

    // Your established pattern for handling FileResponse
    const blob = await response.data.arrayBuffer().then(
        buf => new Blob([buf], { type: response.data.type })
    );

    const text = await blob.text();
    parks.value = JSON.parse(text);
  } catch (error) {
    console.error("API Error:", error);
  }
});

// Safeguard against null/undefined during the async fetch
const freeCount = computed(() =>
    Array.isArray(parks.value) ? parks.value.filter(s => s.status === 'Available').length : 0
);

const occupiedCount = computed(() =>
    Array.isArray(parks.value) ? parks.value.filter(s => s.status === 'Occupied').length : 0
);

function handleSpaceClick(spot: any) {
  console.log('Action on:', spot);
}
</script>

<template>
  <v-app>
    <v-main class="bg-white">
      <v-container max-width="600" class="py-8">
        <header class="text-center mb-6">
          <h1 class="text-h4 font-weight-black text-black">AUK Parking System</h1>
          <p class="text-grey-darken-1">Real-time parking availability</p>
        </header>

        <v-row class="mb-10 text-center" justify="center">
          <v-col cols="4">
            <div class="text-h4 font-weight-bold text-green-darken-1">{{ freeCount }}</div>
            <div class="text-caption font-weight-bold text-grey">Available</div>
          </v-col>
          <v-col cols="4">
            <div class="text-h4 font-weight-bold text-red-darken-1">{{ occupiedCount }}</div>
            <div class="text-caption font-weight-bold text-grey">Occupied</div>
          </v-col>
        </v-row>

        <ParkingGrid :spots="parks" @spot-click="handleSpaceClick" />
      </v-container>
    </v-main>
  </v-app>
</template>