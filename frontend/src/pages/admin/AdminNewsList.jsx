import { useCallback, useEffect, useState } from "react";
import { Link } from "react-router-dom";
import {
  deleteNews,
  getPagedNews,
  changeNewsStatus,
  setFeatured,
} from "../../api/newsApi";
import { extractErrorMessage } from "../../api/client";
import StatusBadge from "../../components/StatusBadge";
import Loading from "../../components/Loading";
import ErrorMessage from "../../components/ErrorMessage";
import { NEWS_STATUS, NEWS_STATUS_OPTIONS } from "../../constants/newsStatus";

const PAGE_SIZE = 12;

export default function AdminNewsList() {
  const [result, setResult] = useState(null);
  const [pageNumber, setPageNumber] = useState(1);
  const [statusFilter, setStatusFilter] = useState("");
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState(null);
  const [savingId, setSavingId] = useState(null);

  const loadNews = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      // The status filter is applied by the API (admins only), so it covers every page.
      const response = await getPagedNews({
        pageNumber,
        pageSize: PAGE_SIZE,
        status: statusFilter || undefined,
      });
      if (!response.isSuccess) {
        throw new Error(response.message || "دریافت اخبار ناموفق بود.");
      }
      setResult(response.data);
    } catch (err) {
      setError(err instanceof Error ? err.message : extractErrorMessage(err));
    } finally {
      setIsLoading(false);
    }
  }, [pageNumber, statusFilter]);

  useEffect(() => {
    loadNews();
  }, [loadNews]);

  const handleFilterChange = (value) => {
    setPageNumber(1);
    setStatusFilter(value);
  };

  const handleStatusChange = async (news, newStatus) => {
    setSavingId(news.id);
    setError(null);
    try {
      const response = await changeNewsStatus(news.id, newStatus);
      if (!response.isSuccess) {
        throw new Error(response.message || "تغییر وضعیت ناموفق بود.");
      }
      await loadNews();
    } catch (err) {
      setError(err instanceof Error ? err.message : extractErrorMessage(err));
    } finally {
      setSavingId(null);
    }
  };

  const handleFeaturedToggle = async (news) => {
    setSavingId(news.id);
    setError(null);
    try {
      const response = await setFeatured(news.id, !news.isFeatured);
      if (!response.isSuccess) {
        throw new Error(response.message || "تغییر وضعیت ویژه ناموفق بود.");
      }
      await loadNews();
    } catch (err) {
      setError(err instanceof Error ? err.message : extractErrorMessage(err));
    } finally {
      setSavingId(null);
    }
  };

  const handleDelete = async (id) => {
    if (!window.confirm("آیا از حذف این خبر مطمئن هستید؟")) return;

    try {
      const response = await deleteNews(id);
      if (!response.isSuccess) {
        throw new Error(response.message || "حذف خبر ناموفق بود.");
      }
      await loadNews();
    } catch (err) {
      setError(err instanceof Error ? err.message : extractErrorMessage(err));
    }
  };

  // Only the very first load replaces the page; later loads keep the filter mounted.
  if (isLoading && !result) {
    return <Loading label="در حال بارگذاری اخبار..." />;
  }

  const items = result?.items || [];

  return (
    <section>
      <div className="admin-page-header">
        <div>
          <h1>مدیریت اخبار</h1>
          <p>اخبار ثبت‌شده را مدیریت کنید.</p>
        </div>
        <Link className="admin-button" to="/admin/news/new">
          + خبر جدید
        </Link>
      </div>

      <div className="admin-filters">
        <label>
          فیلتر وضعیت
          <select
            value={statusFilter}
            onChange={(e) => handleFilterChange(e.target.value)}
          >
            <option value="">همه وضعیت‌ها</option>
            {NEWS_STATUS_OPTIONS.map((option) => (
              <option key={option.value} value={option.value}>
                {option.label}
              </option>
            ))}
          </select>
        </label>
        {isLoading && <small className="admin-muted">در حال بارگذاری...</small>}
      </div>

      <ErrorMessage message={error} onRetry={loadNews} />

      {!error && !isLoading && items.length === 0 && (
        <p className="state-message">خبری یافت نشد.</p>
      )}

      {!error && items.length > 0 && (
        <>
          <div className="admin-table-wrapper">
            <table className="admin-table">
              <thead>
                <tr>
                  <th>عنوان</th>
                  <th>دسته‌بندی</th>
                  <th>شهر</th>
                  <th>نویسنده</th>
                  <th>تاریخ</th>
                  <th>بازدید</th>
                  <th>وضعیت</th>
                  <th>عملیات</th>
                </tr>
              </thead>
              <tbody>
                {items.map((news) => (
                  <tr key={news.id}>
                    <td>
                      {news.title}
                      {news.isFeatured && (
                        <span className="status-badge status-badge--pending">
                          ویژه
                        </span>
                      )}
                    </td>
                    <td>{news.categoryName || "—"}</td>
                    <td>{news.cityName || "—"}</td>
                    <td>{news.writerName || "—"}</td>
                    <td>
                      {news.publicationDate
                        ? new Date(news.publicationDate).toLocaleDateString(
                            "fa-IR",
                          )
                        : "—"}
                    </td>
                    <td>{(news.viewCount ?? 0).toLocaleString("fa-IR")}</td>
                    <td>
                      <div className="admin-status-cell">
                        <StatusBadge status={news.status} />
                        <select
                          value={news.status}
                          disabled={savingId === news.id}
                          onChange={(e) =>
                            handleStatusChange(news, e.target.value)
                          }
                        >
                          {NEWS_STATUS_OPTIONS.map((option) => (
                            <option key={option.value} value={option.value}>
                              {option.label}
                            </option>
                          ))}
                        </select>
                      </div>
                    </td>
                    <td className="admin-actions">
                      <Link to={`/admin/news/edit/${news.id}`}>ویرایش</Link>
                      {news.status === NEWS_STATUS.Published && (
                        <button
                          type="button"
                          disabled={savingId === news.id}
                          onClick={() => handleFeaturedToggle(news)}
                        >
                          {news.isFeatured ? "حذف از ویژه" : "ویژه کردن"}
                        </button>
                      )}
                      <button
                        type="button"
                        className="admin-button admin-button--danger"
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
    </section>
  );
}
