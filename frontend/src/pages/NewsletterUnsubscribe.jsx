import { useState } from "react";
import { Link, useSearchParams } from "react-router-dom";
import { unsubscribeFromNewsletter } from "../api/newsletterApi";
import { extractErrorMessage } from "../api/client";
import { useSeo } from "../hooks/useSeo";

export default function NewsletterUnsubscribe() {
  useSeo({ title: "لغو عضویت در خبرنامه" });

  const [searchParams] = useSearchParams();
  const token = searchParams.get("token") || "";

  const [isSubmitting, setIsSubmitting] = useState(false);
  const [message, setMessage] = useState(null);
  const [error, setError] = useState(
    token ? null : "لینک لغو عضویت نامعتبر است.",
  );

  // Cancelling needs an explicit click, so mail scanners that only open links
  // can not unsubscribe somebody by accident.
  const handleUnsubscribe = async () => {
    if (isSubmitting) return;

    setIsSubmitting(true);
    setError(null);

    try {
      const res = await unsubscribeFromNewsletter(token);
      setMessage(res.message || "عضویت شما در خبرنامه لغو شد.");
    } catch (err) {
      setError(extractErrorMessage(err));
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div className="auth-page">
      <h1>لغو عضویت در خبرنامه</h1>

      {error && <p className="state-message state-message--error">{error}</p>}

      {message ? (
        <p className="state-message state-message--success">{message}</p>
      ) : (
        token && (
          <>
            <p>برای لغو دریافت خبرنامه، روی دکمهٔ زیر کلیک کنید.</p>
            <button
              type="button"
              className="admin-button"
              onClick={handleUnsubscribe}
              disabled={isSubmitting}
            >
              {isSubmitting ? "در حال انجام..." : "لغو عضویت"}
            </button>
          </>
        )
      )}

      <p>
        <Link to="/">بازگشت به صفحه اصلی</Link>
      </p>
    </div>
  );
}
