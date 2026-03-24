<script setup lang="ts">
import { ref, onMounted, computed } from 'vue';
import { ApiClient } from './api/generated';
import ParkingGrid from './components/parking/ParkingGrid.vue';
import axios from 'axios';

// Instantiate the NSwag generated client
const api = new ApiClient(
    import.meta.env.VITE_API_BASE_URL || 'http://localhost:5102',
    axios
);

const spots = ref<any[]>([]);

const fetchParking = async () => {
  try {
    // NSwag handles the JSON transformation automatically
    const response = await api.getAllParkingSpots();
    spots.value = response;
  } catch (err) {
    console.error("Failed to fetch spots", err);
  }
};

onMounted(fetchParking);

const freeCount = computed(() => spots.value.filter(s => s.status === 'Available').length);
const occupiedCount = computed(() => spots.value.filter(s => s.status === 'Occupied').length);

function handleSpaceClick(spot: any) {
  console.log('Booking spot:', spot.name);
  // Add booking dialog logic here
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

        <ParkingGrid :spots="spots" @spot-click="handleSpaceClick" />
      </v-container>
    </v-main>
  </v-app>
</template>