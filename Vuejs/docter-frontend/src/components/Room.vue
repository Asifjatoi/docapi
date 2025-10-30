<template>
  <div class="container mt-4">
    <h2 class="text-success mb-3">Rooms Management</h2>

    <div v-if="error" class="alert alert-danger">{{ error }}</div>

    <!-- Add / Update Room Form -->
    <div class="card p-3 mb-4 shadow">
      <h4 class="text-primary">{{ editMode ? "Update Room" : "Add New Room" }}</h4>
      <form @submit.prevent="saveRoom">
        <div class="mb-3">
          <label class="form-label">Room Number</label>
          <input
            v-model="room.roomNumber"
            class="form-control"
            placeholder="Enter Room Number"
            required
          />
        </div>
        <div class="mb-3">
          <label class="form-label">Room Type</label>
          <input
            v-model="room.roomType"
            class="form-control"
            placeholder="Enter Room Type"
            required
          />
        </div>

        <button type="submit" class="btn btn-success">
          {{ editMode ? "Update" : "Save" }}
        </button>
        <button
          v-if="editMode"
          type="button"
          @click="resetForm"
          class="btn btn-secondary ms-2"
        >
          Cancel
        </button>
      </form>
    </div>

    <!-- Rooms Table -->
    <table class="table table-bordered table-striped shadow">
      <thead class="table-success">
        <tr>
          <th>ID</th>
          <th>Room Number</th>
          <th>Room Type</th>
          <th style="width:160px;">Actions</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="r in rooms" :key="r.roomID">
          <td>{{ r.roomID }}</td>
          <td>{{ r.roomNumber }}</td>
          <td>{{ r.roomType }}</td>
          <td>
            <button class="btn btn-warning btn-sm me-2" @click="editRoom(r)">
              Edit
            </button>
            <button class="btn btn-danger btn-sm" @click="deleteRoom(r.roomID)">
              Delete
            </button>
          </td>
        </tr>
        <tr v-if="rooms.length === 0">
          <td colspan="4" class="text-center">No rooms found.</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script>
import axios from "axios";

export default {
  name: "Rooms",
  data() {
    return {
      rooms: [],
      room: { roomID: 0, roomNumber: "", roomType: "" }, // ✅ camelCase to match API
      editMode: false,
      error: "",
      apiUrl: "https://localhost:7200/api/Room", // change port if needed
    };
  },
  methods: {
    async getRooms() {
      try {
        const res = await axios.get(this.apiUrl);
        this.rooms = res.data;
      } catch (err) {
        console.error(err);
        this.error = "Failed to load rooms.";
      }
    },
    async saveRoom() {
      try {
        if (this.editMode) {
          // update
          await axios.put(`${this.apiUrl}/${this.room.roomID}`, this.room);
        } else {
          // create
          await axios.post(this.apiUrl, this.room);
        }
        this.resetForm();
        this.getRooms();
      } catch (err) {
        console.error(err);
        this.error = "Failed to save room.";
      }
    },
    editRoom(r) {
      this.room = { ...r }; // copy object to form
      this.editMode = true;
    },
    async deleteRoom(id) {
      if (!confirm("Are you sure you want to delete this room?")) return;
      try {
        await axios.delete(`${this.apiUrl}/${id}`);
        this.getRooms();
      } catch (err) {
        console.error(err);
        this.error = "Failed to delete room.";
      }
    },
    resetForm() {
      this.room = { roomID: 0, roomNumber: "", roomType: "" };
      this.editMode = false;
    },
  },
  mounted() {
    this.getRooms();
  },
};
</script>
