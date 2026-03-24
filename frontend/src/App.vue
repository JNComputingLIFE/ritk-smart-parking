<script setup lang="ts">
import { ApiClient, type FileResponse } from './api/generated';
import { ref, onMounted } from 'vue';
import axios from "axios";

const api = new ApiClient(
    import.meta.env.VITE_API_BASE_URL || 'http://localhost:5102',
    axios
);

const parks = ref<{ id: number; name: string; status: string }[]>([]);

onMounted(async () => {
  const response = await api.getAllParkingSpots();

  // response.data is the NSwag "wrapped file" object
  // Convert it to a Blob first
  const blob = await response.data.arrayBuffer().then(buf => new Blob([buf], { type: response.data.type }));

  // Then, if the file is JSON, parse it
  const text = await blob.text();
  const json = JSON.parse(text);
  
  parks.value = json; // should be your array of parking spots
});
</script>

<template>
  <div>
    <h1>Parking Spots</h1>
    <ul>
      <li v-for="park in parks" :key="park.id">
        {{ park.name }} - {{ park.status }}
      </li>
    </ul>
  </div>
</template>