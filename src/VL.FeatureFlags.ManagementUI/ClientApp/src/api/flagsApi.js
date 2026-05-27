import axios from 'axios'

/** Base URL of the REST API. Relative so it works on any origin. */
const api = axios.create({ baseURL: '/api/flags' })

export const flagsApi = {
  /** Returns all feature flags. */
  getAll: () => api.get('/').then(r => r.data),

  /** Returns a single flag by key. */
  getByKey: key => api.get(`/${key}`).then(r => r.data),

  /** Creates a new flag. @param {{ key, description, defaultValue, isEnabled }} data */
  create: data => api.post('/', data).then(r => r.data),

  /** Permanently deletes a flag. */
  delete: key => api.delete(`/${key}`).then(r => r.data),

  /** Enables a flag. */
  enable: key => api.post(`/${key}/enable`),

  /** Disables a flag. */
  disable: key => api.post(`/${key}/disable`),

  /**
   * Adds a targeting rule to a flag.
   * @param {string} key
   * @param {{ priority, description, conditionType, attributeName, operator, attributeValue, percentage, returnValue }} rule
   */
  addRule: (key, rule) => api.post(`/${key}/rules`, rule).then(r => r.data),

  /** Removes a targeting rule from a flag. */
  removeRule: (key, ruleId) => api.delete(`/${key}/rules/${ruleId}`),

  /**
   * Evaluates a flag for a user context.
   * @param {string} key
   * @param {{ userId, attributes }} context
   */
  evaluate: (key, context) =>
    api.post(`/${key}/evaluate`, context).then(r => r.data),
}
