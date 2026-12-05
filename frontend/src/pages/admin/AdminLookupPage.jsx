import { useCallback, useEffect, useState } from "react";
import { extractErrorMessage } from "../../api/client";

/**
 * One generic admin page for simple "name + slug" lists (categories, cities, tags).
 *
 * props:
 *  - title / description: page header
 *  - entityLabel: singular label used in messages, e.g. "شهر"
 *  - api: { getAll, create, update, remove } (use a module-level constant, not an inline object)
 *  - slugRequired: tags need a slug; categories and cities generate it when it is left empty
 */
export default function AdminLookupPage({
  title,
  description,
  entityLabel,
  api,
  slugRequired = false,
}) {
  const [items, setItems] = useState([]);
  const [form, setForm] = useState({ name: "", slug: "" });
  const [editingId, setEditingId] = useState(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const load = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      const response = await api.getAll();
      if (!response.isSuccess) throw new Error(response.message || "خطا");
      setItems(response.data || []);
    } catch (err) {
      setError(err instanceof Error ? err.message : extractErrorMessage(err));
    } finally {
      setIsLoading(false);
    }
  }, [api]);

  useEffect(() => {
    load();
  }, [load]);

  const reset = () => {
    setForm({ name: "", slug: "" });
    setEditingId(null);
  };

  const submit = async (event) => {
    event.preventDefault();
    setError(null);
    setIsSubmitting(true);

    const payload = {
      name: form.name.trim(),
      slug: form.slug.trim(),
    };

    try {
      const response = editingId
        ? await api.update(editingId, payload)
        : await api.create(payload);
      if (!response.isSuccess) {
        throw new Error(response.message || `ذخیره ${entityLabel} ناموفق بود.`);
      }
      reset();
      await load();
    } catch (err) {
      setError(err instanceof Error ? err.message : extractErrorMessage(err));
    } finally {
      setIsSubmitting(false);
    }
  };

  const remove = async (id) => {
    if (!window.confirm(`آیا از حذف این ${entityLabel} مطمئن هستید؟`)) return;
    try {
      const response = await api.remove(id);
      if (!response.isSuccess) {
        throw new Error(response.message || `حذف ${entityLabel} ناموفق بود.`);
      }
      await load();
    } catch (err) {
      setError(err instanceof Error ? err.message : extractErrorMessage(err));
    }
  };

  if (isLoading && items.length === 0 && !error) {
    return <p className="state-message">در حال بارگذاری...</p>;
  }

  return (
    <section>
      <div className="admin-page-header">
        <div>
          <h1>{title}</h1>
          <p>{description}</p>
        </div>
      </div>

      {error && <p className="state-message state-message--error">{error}</p>}

      <form className="admin-inline-form" onSubmit={submit}>
        <input
          placeholder={`نام ${entityLabel}`}
          value={form.name}
          maxLength={100}
          onChange={(e) => setForm({ ...form, name: e.target.value })}
          required
        />
        <input
          placeholder={slugRequired ? "Slug (حروف، عدد و خط تیره)" : "Slug (اختیاری)"}
          value={form.slug}
          maxLength={slugRequired ? 100 : 150}
          onChange={(e) => setForm({ ...form, slug: e.target.value })}
          required={slugRequired}
        />
        <button type="submit" className="admin-button" disabled={isSubmitting}>
          {editingId ? "ذخیره تغییرات" : "افزودن"}
        </button>
        {editingId && (
          <button type="button" onClick={reset}>
            انصراف
          </button>
        )}
      </form>

      <div className="admin-table-wrapper">
        <table className="admin-table">
          <thead>
            <tr>
              <th>نام</th>
              <th>Slug</th>
              <th>عملیات</th>
            </tr>
          </thead>
          <tbody>
            {items.map((item) => (
              <tr key={item.id}>
                <td>{item.name}</td>
                <td>{item.slug}</td>
                <td className="admin-actions">
                  <button
                    type="button"
                    onClick={() => {
                      setEditingId(item.id);
                      setForm({ name: item.name || "", slug: item.slug || "" });
                    }}
                  >
                    ویرایش
                  </button>
                  <button
                    type="button"
                    className="admin-button admin-button--danger"
                    onClick={() => remove(item.id)}
                  >
                    حذف
                  </button>
                </td>
              </tr>
            ))}
            {items.length === 0 && !isLoading && (
              <tr>
                <td colSpan={3}>موردی ثبت نشده است.</td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </section>
  );
}
