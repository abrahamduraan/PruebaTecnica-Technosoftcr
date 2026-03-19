<template>
  <div class="page">
    <div class="page-header">
      <div class="page-title-wrap">
        <h1 class="page-title">Personas</h1>
        <p class="page-subtitle">
          Administra el registro de personas, consulta información y actualiza su estado.
        </p>
      </div>

      <button class="btn btn-primary" @click="goToCreate">
        Nueva persona
      </button>
    </div>

    <div class="card">
      <div class="card-section-header">
        <div>
          <h2 class="card-title">Búsqueda y filtros</h2>
          <p class="card-description">
            Busca por identificación, nombre o apellidos.
          </p>
        </div>

        <span class="badge badge-neutral">
          {{ personas.length }} resultado(s)
        </span>
      </div>

<div class="search-toolbar">
  <div class="search-box">
    <label for="search" class="field-label">Buscar persona</label>
    <input
      id="search"
      v-model="search"
      type="text"
      class="input"
      placeholder="Identificación, nombre o apellidos"
      @input="handleSearchInput"
      @keyup.enter="handleSearch"
    />
  </div>

  <div class="search-buttons">
    <button
      class="btn btn-primary"
      @click="handleSearch"
      :disabled="loading"
      type="button"
    >
      Buscar
    </button>

    <button
      class="btn btn-secondary"
      @click="clearSearch"
      :disabled="loading"
      type="button"
    >
      Limpiar
    </button>
  </div>
</div>
</div>

<div v-if="errorMessage" class="alert alert-error">
  {{ errorMessage }}
</div>

    <div v-if="errorMessage" class="alert alert-error">
      {{ errorMessage }}
    </div>

    <div v-if="successMessage" class="alert alert-success">
      {{ successMessage }}
    </div>

    <div class="card">
      <div class="card-section-header">
        <div>
          <h2 class="card-title">Listado de personas</h2>
          <p class="card-description">
            Visualiza la información principal y administra cada registro.
          </p>
        </div>

        <span class="badge badge-neutral">
          Página {{ page }}
        </span>
      </div>

      <div v-if="loading" class="alert alert-info">
        Cargando información...
      </div>

      <template v-else>
        <div v-if="personas.length === 0" class="alert alert-info">
          No se encontraron personas con los criterios indicados.
        </div>

        <div v-else class="table-wrapper">
          <table class="table">
            <thead>
              <tr>
                <th>ID</th>
                <th>Identificación</th>
                <th>Nombre completo</th>
                <th>Correo</th>
                <th>Teléfono</th>
                <th>Estado</th>
                <th>Acciones</th>
              </tr>
            </thead>

            <tbody>
              <tr v-for="p in personas" :key="p.persona_id">
                <td>{{ p.persona_id }}</td>
                <td>{{ p.identificacion }}</td>
                <td>
                  <div style="font-weight: 700;">{{ p.nombre }} {{ p.apellidos }}</div>
                  <div class="field-hint">Persona registrada</div>
                </td>
                <td>{{ p.correo }}</td>
                <td>{{ p.telefono }}</td>
                <td>
                  <span
                    class="badge"
                    :class="p.activo ? 'badge-active' : 'badge-inactive'"
                  >
                    {{ p.activo ? 'Activo' : 'Inactivo' }}
                  </span>
                </td>
                <td>
                  <div class="actions">
                    <button
                      class="btn btn-info btn-sm"
                      @click="viewDetail(p.persona_id)"
                    >
                      Ver
                    </button>

                    <button
                      class="btn btn-warning btn-sm"
                      @click="editPersona(p.persona_id)"
                    >
                      Editar
                    </button>

                    <button
                      class="btn btn-sm"
                      :class="p.activo ? 'btn-danger' : 'btn-success'"
                      @click="toggleEstado(p)"
                      :disabled="estadoLoadingId === p.persona_id"
                    >
                      {{
                        estadoLoadingId === p.persona_id
                          ? 'Procesando...'
                          : p.activo
                            ? 'Inactivar'
                            : 'Activar'
                      }}
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <div class="pagination">
          <button
            class="btn btn-secondary"
            @click="prevPage"
            :disabled="page <= 1 || loading"
          >
            Anterior
          </button>

          <span class="badge badge-neutral">{{ page }}</span>

          <button
            class="btn btn-secondary"
            @click="nextPage"
            :disabled="loading || !hasNextPage"
          >
            Siguiente
          </button>
        </div>
      </template>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getPersonas, changePersonaEstado } from '../services/personaService'

const router = useRouter()

const personas = ref([])
const search = ref('')
const page = ref(1)
const pageSize = 10
const loading = ref(false)
const estadoLoadingId = ref(null)
const errorMessage = ref('')
const successMessage = ref('')
const hasNextPage = ref(false)

let searchTimeout = null

const loadData = async () => {
  loading.value = true
  errorMessage.value = ''

  try {
    const data = await getPersonas(search.value, page.value, pageSize)

    let result = []

    if (Array.isArray(data)) {
      result = data
    } else if (Array.isArray(data?.items)) {
      result = data.items
    } else if (Array.isArray(data?.data)) {
      result = data.data
    }

    personas.value = result
    hasNextPage.value = result.length === pageSize
  } catch (error) {
    personas.value = []
    hasNextPage.value = false
    errorMessage.value =
      error?.response?.data?.message ||
      error?.response?.data ||
      'Error al cargar las personas.'
  } finally {
    loading.value = false
  }
}

const handleSearch = async () => {
  page.value = 1
  await loadData()
}

const handleSearchInput = () => {
  page.value = 1

  if (searchTimeout) {
    clearTimeout(searchTimeout)
  }

  searchTimeout = setTimeout(async () => {
    await loadData()
  }, 400)
}

const clearSearch = async () => {
  search.value = ''
  page.value = 1
  await loadData()
}

const prevPage = async () => {
  if (page.value <= 1) return
  page.value--
  await loadData()
}

const nextPage = async () => {
  if (!hasNextPage.value) return
  page.value++
  await loadData()
}

const goToCreate = () => {
  router.push('/personas/nueva')
}

const viewDetail = (id) => {
  router.push(`/personas/${id}`)
}

const editPersona = (id) => {
  router.push(`/personas/${id}/editar`)
}

const toggleEstado = async (p) => {
  errorMessage.value = ''
  successMessage.value = ''
  estadoLoadingId.value = p.persona_id

  try {
    await changePersonaEstado(p.persona_id, !p.activo)
    successMessage.value = 'Estado actualizado correctamente.'
    await loadData()
  } catch (error) {
    errorMessage.value =
      error?.response?.data?.message ||
      error?.response?.data ||
      'Error al cambiar el estado.'
  } finally {
    estadoLoadingId.value = null
  }
}

onMounted(loadData)
</script>