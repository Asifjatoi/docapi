<template>
  <div class="container mt-4">
    <h2 class="text-success mb-3">Doctor Management</h2>

    <!-- Add / Update Doctor Form -->
    <div class="card p-3 mb-4">
      <h4 class="text-primary">
        {{ editMode ? "Update Doctor" : "Add New Doctor" }}
      </h4>
      <form @submit.prevent="handleSubmit">
        <div class="mb-2">
          <label class="form-label">Doctor Name</label>
          <input v-model="doctorForm.doctorName" type="text" class="form-control" required />
        </div>
        <div class="mb-2">
          <label class="form-label">Specialty</label>
          <input v-model="doctorForm.specialty" type="text" class="form-control" required />
        </div>
        <button type="submit" class="btn btn-success">
          {{ editMode ? "Update" : "Save" }}
        </button>
        <button v-if="editMode" type="button" class="btn btn-secondary ms-2" @click="resetForm">Cancel</button>
      </form>
    </div>

    <!-- Doctor List Table -->
    <div class="card p-3">
      <h4 class="text-primary">Doctors List</h4>
      <table class="table table-bordered">
        <thead class="table-light">
          <tr>
            <th>ID</th>
            <th>Name</th>
            <th>Specialty</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="doc in doctors" :key="doc.id">
            <td>{{ doc.id }}</td>
            <td>{{ doc.doctorName }}</td>
            <td>{{ doc.specialty }}</td>
            <td>
              <button class="btn btn-warning btn-sm me-2" @click="editDoctor(doc)">Edit</button>
              <button class="btn btn-danger btn-sm" @click="deleteDoctor(doc.id)">Delete</button>
            </td>
          </tr>
          <tr v-if="doctors.length === 0">
            <td colspan="4" class="text-center">No doctors found.</td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script>
import axios from "axios";

export default {
  name: "DoctorCrud",
  data() {
    return {
      doctors: [],
      doctorForm: {
        id: 0,
        doctorName: "",
        specialty: "",
      },
      editMode: false,
      apiUrl: "https://localhost:7200/api/Docter", // <-- check spelling in your API route
    };
  },
  mounted() {
    this.fetchDoctors();
  },
  methods: {
    async fetchDoctors() {
      try {
        const response = await axios.get(this.apiUrl);
        this.doctors = response.data;
      } catch (error) {
        console.error("Error fetching doctors:", error);
      }
    },
    async handleSubmit() {
      if (this.editMode) {
        await this.updateDoctor();
      } else {
        await this.createDoctor();
      }
    },
    async createDoctor() {
      try {
        const response = await axios.post(this.apiUrl, this.doctorForm);
        this.doctors.push(response.data);
        this.resetForm();
      } catch (error) {
        console.error("Error creating doctor:", error);
      }
    },
    async updateDoctor() {
      try {
        await axios.put(`${this.apiUrl}/${this.doctorForm.id}`, this.doctorForm);
        this.fetchDoctors();
        this.resetForm();
      } catch (error) {
        console.error("Error updating doctor:", error);
      }
    },
    async deleteDoctor(id) {
      if (!confirm("Are you sure you want to delete this doctor?")) return;
      try {
        await axios.delete(`${this.apiUrl}/${id}`);
        this.doctors = this.doctors.filter((doc) => doc.id !== id);
      } catch (error) {
        console.error("Error deleting doctor:", error);
      }
    },
    editDoctor(doc) {
      this.editMode = true;
      this.doctorForm = { ...doc }; // copy doctor data to form
    },
    resetForm() {
      this.editMode = false;
      this.doctorForm = { id: 0, doctorName: "", specialty: "" };
    },
  },
};
</script>

<style>
.container {
  max-width: 800px;
}
</style>
