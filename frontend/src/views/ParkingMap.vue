<script setup lang="ts">
import ParkingGrid from '../components/parking/ParkingGrid.vue';

defineProps<{
  parks: any[];
  freeCount: number;
  occupiedCount: number;
}>();
</script>

<template>
  <v-container max-width="500" class="parking-system-container py-8">
    <header class="text-center mb-6">
      <h1 class="text-h4 font-weight-black">AUK Parking System</h1>
      <p class="text-grey-darken-1 text-subtitle-2">Real-time parking availability</p>
    </header>

    <v-row class="mb-8 text-center" justify="center">
      <v-col cols="4">
        <div class="stat-value text-green">{{ freeCount }}</div>
        <div class="stat-label">Available</div>
      </v-col>
      <v-col cols="4">
        <div class="stat-value text-red">{{ occupiedCount }}</div>
        <div class="stat-label">Occupied</div>
      </v-col>
    </v-row>

    <ParkingGrid :spots="parks" />

    <footer class="d-flex justify-center ga-8 mt-10">
      <div class="legend-item"><div class="legend-box is-free"></div><span>Free</span></div>
      <div class="legend-item"><div class="legend-box is-occupied"></div><span>Unavailable</span></div>
    </footer>
  </v-container>
</template>

<style scoped>
.stat-value { font-size: 2.5rem; font-weight: 800; line-height: 1; }
.stat-label { font-size: 0.875rem; font-weight: 600; color: #757575; }
.legend-item { display: flex; align-items: center; gap: 8px; font-weight: 700; font-size: 0.9rem; }
.legend-box { width: 22px; height: 22px; border: 2px solid #000; border-radius: 4px; }
.is-free { background-color: #58c160; }
.is-occupied { background-color: #d85145; }
</style>