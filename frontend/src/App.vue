<script setup lang="ts">
import { ref, onMounted, computed } from 'vue';
import axios from 'axios';
import { ApiClient } from './api/generated';
import ParkingMap from './views/ParkingMap.vue';

const api = new ApiClient(
    import.meta.env.VITE_API_BASE_URL || 'http://localhost:5102',
    axios
);

const parks = ref<any[]>([]);

onMounted(async () => {
  try {
    const response = await api.getAllParkingSpots();
    // Your established FileResponse/Blob pattern
    const blob = await response.data.arrayBuffer().then(
        buf => new Blob([buf], { type: response.data.type })
    );
    const text = await blob.text();
    parks.value = JSON.parse(text);
  } catch (error) {
    console.error("API Error:", error);
  }
});

const freeCount = computed(() =>
    Array.isArray(parks.value) ? parks.value.filter(s => s.status === 'Available' && s.name !== 'TREE').length : 0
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
      <ParkingMap
          :parks="parks"
          :free-count="freeCount"
          :occupied-count="occupiedCount"
          @spot-click="handleSpaceClick"
      />
    </v-main>
  </v-app>
</template>