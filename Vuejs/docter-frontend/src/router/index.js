
import { createRouter, createWebHistory } from 'vue-router'
import Patientcrud from '../components/Patientcrud.vue'
import PatientList from '../components/PatientList.vue'
import Home from '../components/Home.Vue'
import AppoinmentCrud from '../components/AppoinmentCrud.vue'
import Docter from '../components/Docter.vue'
import Room from '../components/Room.vue'
const routes = [
  { path: '/patient', name: 'patients', component: Patientcrud },
  { path: '/home', name: 'home', component: Home },
  { path: '/appoinment', name: 'appoinment', component: AppoinmentCrud },
  { path: '/patientlist', name: 'patientlist', component: PatientList },
  {path:'/docter', name: 'docter',component: Docter},
  {path:'/room', name: 'room',component: Room}
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router