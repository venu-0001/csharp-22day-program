<script setup>
import { ref, onMounted } from 'vue'

// Reactive array that will hold patients.
const patients = ref([])

// Runs automatically when page loads.
onMounted(async () => {

  // Call ASP.NET Core API. – Change the port
  const response =
    await fetch('https://localhost:7261/api/analytics/department-load')

  // Convert JSON into JavaScript objects.
  patients.value =
    await response.json()

})
</script>

<template>

  <h1>CareBridge Patients</h1>

  <table border="1">
  <tr>
    <th>Department Name</th>
    <th>In Patient</th>
    <th>Out Patient</th>
    <th>ED</th>
    <th>Total</th>
  </tr>

  <tr v-for="d in departmentLoad" :key="d.departmentName">
    <td>{{ d.departmentName }}</td>
    <td>{{ d.inpatient }}</td>
    <td>{{ d.outpatient }}</td>
    <td>{{ d.ed }}</td>
    <td>{{ d.total }}</td>
  </tr>
</table>

</template>
