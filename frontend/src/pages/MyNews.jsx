import { useCallback, useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { deleteNews, getMyNews } from "../api/newsApi";
import { extractErrorMessage } from "../api/client";
import { useSeo } from "../hooks/useSeo";
import StatusBadge from "../components/StatusBadge";
import Loading from "../components/Loading";
import ErrorMessage from "../components/ErrorMessage";

const PAGE_SIZE = 10;

export default function MyNews() {
  useSeo({ title: "خبرهای من" });

  const [result, setResult] = useState(null);
  const [pageNumber, setPageNumber] = useState(1);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState(null);
  const [deletingId, setDeletingId] = useState(null);

  const load = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      const response = await getMyNews({ pageNumber, pageSize: PAGE_SIZE });
      if (!response.isSuccess) {
        throw new Error(response.message || "دریافت خبرها ناموفق بود.");
      }
      setResult(response.data);
    } catch (err) {
      setError(err instanceof Error ? err.message : extractErrorMessage(err));
    } finally {
      setIsLoading(false);
    }
  }, [pageNumber]);

  useEffect(() => {
    load();
  }, [load]);

  const handleDelete = async (id) => {
    if (deletingId) return;
    if (!window.confirm("آیا از حذف این خبر مطمئن هستید؟")) return;

    setDeletingId(id);
    try {
      const response = await deleteNews(id);
      if (!response.isSuccess) {
        throw new Error(response.message || "حذف خبر ناموفق بود.");
      }
      await load();
    } catch (err) {
      setError(err instanceof Error ? err.message : extractErrorMessage(err));
    } finally {
      setDeletingId(null);
    }
  };

  const items = result?.items || [];

  return (
    <div className="home-page">
      <div className="admin-page-header">
        <div>
          <h1>خبرهای من</h1>
          <p>وضعیت خبرهایی که ثبت کرده‌اید را اینجا ببینید.</p>
        </div>
        <Link className="admin-button" to="/news/new">
          + ثبت خبر جدید
        </Link>
      </div>

      {isLoading && !result && <Loading label="در حال بارگذاری..." />}
      <ErrorMessage message={error} onRetry={load} />

      {!isLoading && !error && items.length === 0 && (
        <p className="state-message">هنوز خبری ثبت نکرده‌اید.</p>
      )}

      {items.length > 0 && (
        <>
          <div className="admin-table-wrapper">
            <table className="admin-table">
              <thead>
                <tr>
                  <th>عنوان</th>
                  <th>دسته‌بندی</th>
                  <th>تاریخ</th>
                  <th>وضعیت</th>
                  <th>عملیات</th>
                </tr>
              </thead>
              <tbody>
                {items.map((news) => (
                  <tr key={news.id}>
                    <td>{news.title}</td>
                    <td>{news.categoryName || "—"}</td>
                    <td>
                      {news.publicationDate
                        ? new Date(news.publicationDate).toLocaleDateString("fa-IR")
                        : "—"}
                    </td>
                    <td>
                      <StatusBadge status={news.status} />
                    </td>
                    <td className="admin-actions">
                      <Link to={`/news/${news.slug}`}>مشاهده</Link>
                      <button
                        type="button"
                        className="admin-button admin-button--danger"
                        disabled={deletingId === news.id}
                        onClick={() => handleDelete(news.id)}
                      >
                        حذف
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          {result.totalPages > 1 && (
            <div className="pagination">
              <button
                type="button"
                disabled={!result.hasPreviousPage || isLoading}
                onClick={() => setPageNumber((page) => page - 1)}
              >
                قبلی
              </button>
              <span>
                صفحه {result.pageNumber} از {result.totalPages}
              </span>
              <button
                type="button"
                disabled={!result.hasNextPage || isLoading}
                onClick={() => setPageNumber((page) => page + 1)}
              >
                بعدی
              </button>
            </div>
          )}
        </>
      )}
    </div>
  );
}
