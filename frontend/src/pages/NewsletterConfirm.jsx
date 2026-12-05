import { useEffect, useRef, useState } from "react";
import { Link, useSearchParams } from "react-router-dom";
import { confirmNewsletter } from "../api/newsletterApi";
import { extractErrorMessage } from "../api/client";
import { useSeo } from "../hooks/useSeo";

export default function NewsletterConfirm() {
  useSeo({ title: "تأیید عضویت در خبرنامه" });

  const [searchParams] = useSearchParams();
  const token = searchParams.get("token") || "";

  const [status, setStatus] = useState(token ? "loading" : "error"); // loading | done | error
  const [message, setMessage] = useState(
    token ? null : "لینک تأیید عضویت نامعتبر است.",
  );
  // The token is single-use: never send it twice (React StrictMode runs effects twice in development).
  const startedFor = useRef(null);

  useEffect(() => {
    if (!token || startedFor.current === token) return;
    startedFor.current = token;

    confirmNewsletter(token)
      .then((res) => {
        setStatus("done");
        // The API answers with the same neutral message for valid and invalid links.
        setMessage(
          res.message ||
            "اگر لینک معتبر باشد، عضویت شما در خبرنامه فعال شده است.",
        );
      })
      .catch((err) => {
        setStatus("error");
        setMessage(extractErrorMessage(err));
      });
  }, [token]);

  return (
    <div className="auth-page">
      <h1>تأیید عضویت در خبرنامه</h1>

      {status === "loading" && (
        <p className="state-message">در حال بررسی لینک...</p>
      )}
      {status === "done" && (
        <p className="state-message state-message--success">{message}</p>
      )}
      {status === "error" && (
        <p className="state-message state-message--error">{message}</p>
      )}

      <p>
        <Link to="/">بازگشت به صفحه اصلی</Link>
      </p>
    </div>
  );
}
