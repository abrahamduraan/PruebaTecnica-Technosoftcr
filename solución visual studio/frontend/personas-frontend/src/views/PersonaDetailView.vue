<template>
  <div class="page">
    <div class="page-header">
      <div class="page-title-wrap">
        <h1 class="page-title">Detalle de persona</h1>
        <p class="page-subtitle">
          Consulta la información general y direcciones registradas.
        </p>
      </div>

      <div class="actions">
        <button class="btn btn-outline" @click="goBack">
          Volver
        </button>
        <button
          v-if="persona"
          class="btn btn-warning"
          @click="goToEdit"
        >
          Editar persona
        </button>
      </div>
    </div>

    <div v-if="loading" class="card">
      <div class="card-section-header">
        <div>
          <h2 class="card-title">Cargando detalle</h2>
          <p class="card-description">
            Estamos obteniendo la información de la persona seleccionada.
          </p>
        </div>
      </div>
    </div>

    <div v-else-if="errorMessage" class="alert alert-error">
      {{ errorMessage }}
    </div>

    <template v-else-if="persona">
      <div class="card">
        <div class="card-section-header">
          <div>
            <h2 class="card-title">
              {{ persona.nombre }} {{ persona.apellidos }}
            </h2>
            <p class="card-description">
              Identificación: {{ persona.identificacion }}
            </p>
          </div>

          <span
            class="badge"
            :class="persona.activo ? 'badge-active' : 'badge-inactive'"
          >
            {{ persona.activo ? 'Activo' : 'Inactivo' }}
          </span>
        </div>

        <div class="section-divider"></div>

        <div class="form-grid">
          <div class="field col-6">
            <label class="field-label">ID</label>
            <input class="input" :value="persona.persona_id" disabled />
          </div>

          <div class="field col-6">
            <label class="field-label">Identificación</label>
            <input class="input" :value="persona.identificacion" disabled />
          </div>

          <div class="field col-6">
            <label class="field-label">Nombre</label>
            <input class="input" :value="persona.nombre" disabled />
          </div>

          <div class="field col-6">
            <label class="field-label">Apellidos</label>
            <input class="input" :value="persona.apellidos" disabled />
          </div>

          <div class="field col-6">
            <label class="field-label">Fecha de nacimiento</label>
            <input
              class="input"
              :value="formatDate(persona.fecha_nacimiento)"
              disabled
            />
          </div>

          <div class="field col-6">
            <label class="field-label">Correo electrónico</label>
            <input class="input" :value="persona.correo" disabled />
          </div>

          <div class="field col-6">
            <label class="field-label">Teléfono</label>
            <input class="input" :value="persona.telefono" disabled />
          </div>
        </div>
      </div>

      <div class="card">
        <div class="card-section-header">
          <div>
            <h2 class="card-title">Direcciones registradas</h2>
            <p class="card-description">
              Se muestran todas las direcciones asociadas a la persona.
            </p>
          </div>

          <span class="badge badge-neutral">
            {{ persona.direcciones?.length || 0 }} dirección(es)
          </span>
        </div>

        <div
          v-if="!persona.direcciones || persona.direcciones.length === 0"
          class="alert alert-info"
        >
          No hay direcciones registradas para esta persona.
        </div>

        <div v-else class="table-wrapper">
          <table class="table">
            <thead>
              <tr>
                <th>ID</th>
                <th>Provincia</th>
                <th>Cantón</th>
                <th>Distrito</th>
                <th>Dirección exacta</th>
                <th>Principal</th>
              </tr>
            </thead>
            <tbody>
              <tr
                v-for="direccion in persona.direcciones"
                :key="direccion.direccion_id || `${direccion.provincia}-${direccion.canton}-${direccion.distrito}`"
              >
                <td>{{ direccion.direccion_id || '-' }}</td>
                <td>{{ direccion.provincia }}</td>
                <td>{{ direccion.canton }}</td>
                <td>{{ direccion.distrito }}</td>
                <td>{{ direccion.direccion_exacta }}</td>
                <td>
                  <span
                    class="badge"
                    :class="direccion.es_principal ? 'badge-active' : 'badge-neutral'"
                  >
                    {{ direccion.es_principal ? 'Principal' : 'Secundaria' }}
                  </span>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </template>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { getPersonaById } from '../services/personaService'

const route = useRoute()
const router = useRouter()

const persona = ref(null)
const loading = ref(false)
const errorMessage = ref('')

const loadPersona = async () => {
  loading.value = true
  errorMessage.value = ''

  try {
    const data = await getPersonaById(route.params.id)
    persona.value = data
  } catch (error) {
    errorMessage.value =
      error?.response?.data?.message ||
      error?.response?.data ||
      'No se pudo cargar el detalle de la persona.'
  } finally {
    loading.value = false
  }
}

const goBack = () => {
  router.push('/personas')
}

const goToEdit = () => {
  router.push(`/personas/${route.params.id}/editar`)
}

const formatDate = (value) => {
  if (!value) return ''
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return value
  return date.toLocaleDateString()
}

onMounted(loadPersona)
</script>