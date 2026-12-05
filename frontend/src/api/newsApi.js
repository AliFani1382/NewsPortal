import { apiClient } from "./client";

// "status" (Draft | PendingReview | Published | Rejected) is honoured for admins only.
export function getPagedNews({
  pageNumber = 1,
  pageSize = 10,
  categoryId,
  cityId,
  search,
  status,
} = {}) {
  return apiClient
    .get("/news", {
      params: { pageNumber, pageSize, categoryId, cityId, search, status },
    })
    .then((res) => res.data);
}

// News submitted by the signed-in user (every status).
export function getMyNews({ pageNumber = 1, pageSize = 10 } = {}) {
  return apiClient
    .get("/news/mine", { params: { pageNumber, pageSize } })
    .then((res) => res.data);
}

export function getNewsById(id) {
  return apiClient.get(`/news/${id}`).then((res) => res.data);
}

export function getNewsBySlug(slug) {
  return apiClient.get(`/news/by-slug/${slug}`).then((res) => res.data);
}

export function getRelatedNews(id, count = 5) {
  return apiClient
    .get(`/news/${id}/related`, { params: { count } })
    .then((res) => res.data);
}

export function getPopularNews(count = 5) {
  return apiClient
    .get("/news/popular", { params: { count } })
    .then((res) => res.data);
}

export function getFeaturedNews(count = 5) {
  return apiClient
    .get("/news/featured", { params: { count } })
    .then((res) => res.data);
}

export function incrementViewCount(id) {
  return apiClient.post(`/news/${id}/view`).then((res) => res.data);
}

export function setFeatured(id, isFeatured) {
  return apiClient
    .put(`/news/${id}/featured`, null, { params: { isFeatured } })
    .then((res) => res.data);
}

function buildNewsFormData(dto) {
  const formData = new FormData();
  formData.append("title", dto.title);
  formData.append("content", dto.content);
  formData.append("categoryId", dto.categoryId);
  if (dto.cityId !== undefined && dto.cityId !== null) {
    formData.append("cityId", dto.cityId);
  }
  (dto.imageFiles || []).forEach((file) => {
    formData.append("imageFiles", file);
  });
  (dto.tagIds || []).forEach((tagId) => {
    formData.append("tagIds", tagId);
  });
  return formData;
}

export function createNews(dto) {
  return apiClient
    .post("/news", buildNewsFormData(dto), {
      headers: { "Content-Type": "multipart/form-data" },
    })
    .then((res) => res.data);
}

export function updateNews(id, dto) {
  return apiClient
    .put(`/news/${id}`, buildNewsFormData(dto), {
      headers: { "Content-Type": "multipart/form-data" },
    })
    .then((res) => res.data);
}

export function deleteNews(id) {
  return apiClient.delete(`/news/${id}`).then((res) => res.data);
}

const NEWS_STATUS_VALUES = {
  Draft: 0,
  PendingReview: 1,
  Published: 2,
  Rejected: 3,
};

export function changeNewsStatus(id, status) {
  return apiClient
    .put(`/news/${id}/status`, { status: NEWS_STATUS_VALUES[status] })
    .then((res) => res.data);
}
