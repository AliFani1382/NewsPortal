import { apiClient } from "./client";

export function subscribeToNewsletter(email) {
  return apiClient
    .post("/newsletter/subscribe", { email })
    .then((res) => res.data);
}

// Double opt-in: the token comes from the link in the confirmation e-mail.
export function confirmNewsletter(token) {
  return apiClient
    .post("/newsletter/confirm", { token })
    .then((res) => res.data);
}

// The token comes from the unsubscribe link of a newsletter e-mail.
export function unsubscribeFromNewsletter(token) {
  return apiClient
    .post("/newsletter/unsubscribe", { token })
    .then((res) => res.data);
}
