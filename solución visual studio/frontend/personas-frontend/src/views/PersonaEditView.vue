<template>
  <div class="page">
    <div class="page-header">
      <div class="page-title-wrap">
        <h1 class="page-title">Editar persona</h1>
        <p class="page-subtitle">
          Actualiza la información general y administra las direcciones asociadas.
        </p>
      </div>

      <button class="btn btn-outline" @click="goBack">
        Volver
      </button>
    </div>

    <div v-if="loadingData" class="card">
      <div class="card-section-header">
        <div>
          <h2 class="card-title">Cargando datos</h2>
          <p class="card-description">
            Estamos obteniendo la información de la persona para editarla.
          </p>
        </div>
      </div>
    </div>

    <div v-else>
      <form @submit.prevent="handleSubmit">
        <div v-if="errorMessage" class="alert alert-error">
          {{ errorMessage }}
        </div>

        <div v-if="successMessage" class="alert alert-success">
          {{ successMessage }}
        </div>

        <div class="card">
          <div class="card-section-header">
            <div>
              <h2 class="card-title">Datos personales</h2>
              <p class="card-description">
                Modifica la información principal de la persona.
              </p>
            </div>
          </div>

          <div class="form-grid">
            <div class="field col-6">
              <label class="field-label">Identificación</label>
              <input
                v-model="form.identificacion"
                class="input"
                :class="{ 'input-error': fieldErrors.identificacion }"
                placeholder="Ingrese la identificación"
              />
              <small v-if="fieldErrors.identificacion" class="field-error">
                {{ fieldErrors.identificacion }}
              </small>
            </div>

            <div class="field col-6">
              <label class="field-label">Nombre</label>
              <input
                v-model="form.nombre"
                class="input"
                :class="{ 'input-error': fieldErrors.nombre }"
                placeholder="Ingrese el nombre"
              />
              <small v-if="fieldErrors.nombre" class="field-error">
                {{ fieldErrors.nombre }}
              </small>
            </div>

            <div class="field col-6">
              <label class="field-label">Apellidos</label>
              <input
                v-model="form.apellidos"
                class="input"
                :class="{ 'input-error': fieldErrors.apellidos }"
                placeholder="Ingrese los apellidos"
              />
              <small v-if="fieldErrors.apellidos" class="field-error">
                {{ fieldErrors.apellidos }}
              </small>
            </div>

            <div class="field col-6">
              <label class="field-label">Fecha de nacimiento</label>
              <input
                v-model="form.fecha_nacimiento"
                type="date"
                class="input"
                :class="{ 'input-error': fieldErrors.fecha_nacimiento }"
              />
              <small v-if="fieldErrors.fecha_nacimiento" class="field-error">
                {{ fieldErrors.fecha_nacimiento }}
              </small>
            </div>

            <div class="field col-6">
              <label class="field-label">Correo electrónico</label>
              <input
                v-model="form.correo"
                type="email"
                class="input"
                :class="{ 'input-error': fieldErrors.correo }"
                placeholder="correo@ejemplo.com"
              />
              <small v-if="fieldErrors.correo" class="field-error">
                {{ fieldErrors.correo }}
              </small>
            </div>

            <div class="field col-6">
              <label class="field-label">Teléfono</label>
              <input
                v-model="form.telefono"
                class="input"
                :class="{ 'input-error': fieldErrors.telefono }"
                placeholder="Ingrese el teléfono"
              />
              <small v-if="fieldErrors.telefono" class="field-error">
                {{ fieldErrors.telefono }}
              </small>
            </div>
          </div>
        </div>

        <div class="card">
          <div class="card-section-header">
            <div>
              <h2 class="card-title">Direcciones</h2>
              <p class="card-description">
                Agrega, edita o elimina direcciones. Debe existir una única dirección principal.
              </p>
            </div>

            <button
              type="button"
              class="btn btn-primary"
              @click="addDireccion"
              :disabled="saving"
            >
              Agregar dirección
            </button>
          </div>

          <div v-if="fieldErrors.direcciones" class="alert alert-error">
            {{ fieldErrors.direcciones }}
          </div>

          <div
            v-for="(d, index) in form.direcciones"
            :key="d.direccion_id || `new-${index}`"
            class="address-card"
          >
            <div class="address-card-header">
              <div class="address-title">
                <span class="address-number">{{ index + 1 }}</span>
                <div>
                  <strong>Dirección {{ index + 1 }}</strong>
                  <div class="field-hint">
                    {{ d.direccion_id ? 'Dirección existente' : 'Nueva dirección' }}
                  </div>
                </div>
              </div>

              <button
                type="button"
                class="btn btn-danger btn-sm"
                @click="removeDireccion(index)"
                :disabled="form.direcciones.length === 1 || saving"
              >
                Eliminar
              </button>
            </div>

            <div class="form-grid">
              <div class="field col-3">
                <label class="field-label">Provincia</label>
                <input
                  v-model="d.provincia"
                  class="input"
                  :class="{ 'input-error': direccionErrors[index]?.provincia }"
                  placeholder="Provincia"
                />
                <small v-if="direccionErrors[index]?.provincia" class="field-error">
                  {{ direccionErrors[index].provincia }}
                </small>
              </div>

              <div class="field col-3">
                <label class="field-label">Cantón</label>
                <input
                  v-model="d.canton"
                  class="input"
                  :class="{ 'input-error': direccionErrors[index]?.canton }"
                  placeholder="Cantón"
                />
                <small v-if="direccionErrors[index]?.canton" class="field-error">
                  {{ direccionErrors[index].canton }}
                </small>
              </div>

              <div class="field col-3">
                <label class="field-label">Distrito</label>
                <input
                  v-model="d.distrito"
                  class="input"
                  :class="{ 'input-error': direccionErrors[index]?.distrito }"
                  placeholder="Distrito"
                />
                <small v-if="direccionErrors[index]?.distrito" class="field-error">
                  {{ direccionErrors[index].distrito }}
                </small>
              </div>

              <div class="field col-3">
                <label class="field-label">Tipo</label>
                <div class="radio-row">
                  <input
                    type="radio"
                    name="principal"
                    :checked="d.es_principal"
                    @change="setPrincipal(index)"
                    :disabled="saving"
                  />
                  <span>Dirección principal</span>
                </div>
              </div>

              <div class="field col-12">
                <label class="field-label">Dirección exacta</label>
                <textarea
                  v-model="d.direccion_exacta"
                  placeholder="Ingrese la dirección exacta"
                  :class="{ 'input-error': direccionErrors[index]?.direccion_exacta }"
                />
                <small v-if="direccionErrors[index]?.direccion_exacta" class="field-error">
                  {{ direccionErrors[index].direccion_exacta }}
                </small>
              </div>
            </div>
          </div>
        </div>

        <div class="form-actions">
          <button
            type="button"
            class="btn btn-secondary"
            @click="goBack"
            :disabled="saving"
          >
            Cancelar
          </button>

          <button class="btn btn-success" type="submit" :disabled="saving">
            {{ saving ? 'Guardando cambios...' : 'Guardar cambios' }}
          </button>
        </div>
      </form>
    </div>
  </div>
</template>

<script setup>
import { reactive, ref, onMounted, nextTick } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import {
  getPersonaById,
  updatePersona,
  addDireccionToPersona,
  updateDireccion,
  deleteDireccion
} from '../services/personaService'

const route = useRoute()
const router = useRouter()

const loadingData = ref(false)
const saving = ref(false)
const errorMessage = ref('')
const successMessage = ref('')
const deletedDireccionIds = ref([])
const fieldErrors = reactive({})
const direccionErrors = ref([])

const form = reactive({
  identificacion: '',
  nombre: '',
  apellidos: '',
  fecha_nacimiento: '',
  correo: '',
  telefono: '',
  direcciones: []
})

const emptyDireccion = (principal = false) => ({
  direccion_id: null,
  provincia: '',
  canton: '',
  distrito: '',
  direccion_exacta: '',
  es_principal: principal
})

const clearValidation = () => {
  errorMessage.value = ''
  successMessage.value = ''

  Object.keys(fieldErrors).forEach((key) => {
    delete fieldErrors[key]
  })

  direccionErrors.value = []
}

const scrollToFirstError = async () => {
  await nextTick()
  const firstError = document.querySelector('.input-error, .alert-error')
  if (firstError) {
    firstError.scrollIntoView({ behavior: 'smooth', block: 'center' })
  }
}

const normalizeDate = (value) => {
  if (!value) return ''
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return ''
  return date.toISOString().split('T')[0]
}

const loadPersona = async () => {
  loadingData.value = true
  errorMessage.value = ''

  try {
    const data = await getPersonaById(route.params.id)

    form.identificacion = data.identificacion || ''
    form.nombre = data.nombre || ''
    form.apellidos = data.apellidos || ''
    form.fecha_nacimiento = normalizeDate(data.fecha_nacimiento)
    form.correo = data.correo || ''
    form.telefono = data.telefono || ''
    form.direcciones = Array.isArray(data.direcciones)
      ? data.direcciones.map(d => ({
          direccion_id: d.direccion_id,
          provincia: d.provincia || '',
          canton: d.canton || '',
          distrito: d.distrito || '',
          direccion_exacta: d.direccion_exacta || '',
          es_principal: !!d.es_principal
        }))
      : []

    if (form.direcciones.length === 0) {
      form.direcciones.push(emptyDireccion(true))
    }
  } catch (error) {
    errorMessage.value =
      error?.response?.data?.message ||
      error?.response?.data ||
      'No se pudo cargar la persona.'
  } finally {
    loadingData.value = false
  }
}

const addDireccion = () => {
  form.direcciones.push(emptyDireccion(false))
}

const removeDireccion = (index) => {
  if (form.direcciones.length === 1) return

  const direccion = form.direcciones[index]
  const wasPrincipal = direccion.es_principal

  if (direccion.direccion_id) {
    deletedDireccionIds.value.push(direccion.direccion_id)
  }

  form.direcciones.splice(index, 1)

  if (wasPrincipal && form.direcciones.length > 0) {
    form.direcciones.forEach((d, i) => {
      d.es_principal = i === 0
    })
  }
}

const setPrincipal = (index) => {
  form.direcciones.forEach((d, i) => {
    d.es_principal = i === index
  })
}

const validate = () => {
  let valid = true
  direccionErrors.value = form.direcciones.map(() => ({}))

  if (!form.identificacion.trim()) {
    fieldErrors.identificacion = 'La identificación es requerida.'
    valid = false
  }

  if (!form.nombre.trim()) {
    fieldErrors.nombre = 'El nombre es requerido.'
    valid = false
  }

  if (!form.apellidos.trim()) {
    fieldErrors.apellidos = 'Los apellidos son requeridos.'
    valid = false
  }

  if (!form.fecha_nacimiento) {
    fieldErrors.fecha_nacimiento = 'La fecha de nacimiento es requerida.'
    valid = false
  }

  if (!form.correo.trim()) {
    fieldErrors.correo = 'El correo es requerido.'
    valid = false
  }

  if (!form.telefono.trim()) {
    fieldErrors.telefono = 'El teléfono es requerido.'
    valid = false
  }

  if (!form.direcciones.length) {
    fieldErrors.direcciones = 'Debe agregar al menos una dirección.'
    valid = false
  }

  const principales = form.direcciones.filter(d => d.es_principal).length
  if (principales !== 1) {
    fieldErrors.direcciones = 'Debe existir una única dirección principal.'
    valid = false
  }

  form.direcciones.forEach((d, index) => {
    if (!d.provincia.trim()) {
      direccionErrors.value[index].provincia = 'La provincia es requerida.'
      valid = false
    }

    if (!d.canton.trim()) {
      direccionErrors.value[index].canton = 'El cantón es requerido.'
      valid = false
    }

    if (!d.distrito.trim()) {
      direccionErrors.value[index].distrito = 'El distrito es requerido.'
      valid = false
    }

    if (!d.direccion_exacta.trim()) {
      direccionErrors.value[index].direccion_exacta = 'La dirección exacta es requerida.'
      valid = false
    }
  })

  return valid
}

const handleSubmit = async () => {
  clearValidation()

  const isValid = validate()
  if (!isValid) {
    errorMessage.value = 'Corrige los campos marcados para continuar.'
    await scrollToFirstError()
    return
  }

  saving.value = true

  try {
    await updatePersona(route.params.id, {
      identificacion: form.identificacion,
      nombre: form.nombre,
      apellidos: form.apellidos,
      fecha_nacimiento: form.fecha_nacimiento,
      correo: form.correo,
      telefono: form.telefono
    })

    for (const direccionId of deletedDireccionIds.value) {
      await deleteDireccion(direccionId)
    }

    for (const d of form.direcciones) {
      const payloadDireccion = {
        provincia: d.provincia,
        canton: d.canton,
        distrito: d.distrito,
        direccion_exacta: d.direccion_exacta,
        es_principal: d.es_principal
      }

      if (d.direccion_id) {
        await updateDireccion(d.direccion_id, payloadDireccion)
      } else {
        await addDireccionToPersona(route.params.id, payloadDireccion)
      }
    }

    successMessage.value = 'La persona fue actualizada correctamente.'
    deletedDireccionIds.value = []

    setTimeout(() => {
      router.push(`/personas/${route.params.id}`)
    }, 700)
  } catch (error) {
    errorMessage.value =
      error?.response?.data?.message ||
      error?.response?.data ||
      'Ocurrió un error al actualizar la persona.'
    await scrollToFirstError()
  } finally {
    saving.value = false
  }
}

const goBack = () => {
  router.push('/personas')
}

onMounted(loadPersona)
</script>