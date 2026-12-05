import { useEffect, useState } from "react";
import { Link, useSearchParams } from "react-router-dom";
import NewsCard from "../components/NewsCard";
import { getPagedNews, getPopularNews, getFeaturedNews } from "../api/newsApi";
import { getAllCategories } from "../api/categoryApi";
import { getAllCities } from "../api/cityApi";
import { getNewsCoverImage } from "../api/imageUrl";
import { extractErrorMessage } from "../api/client";
import { MAX_SEARCH_LENGTH } from "../utils/newsValidation";
import { useSeo } from "../hooks/useSeo";
import Loading from "../components/Loading";
import ErrorMessage from "../components/ErrorMessage";

const PAGE_SIZE = 12;

export default function Home() {
  useSeo({});

  // The filters live in the URL, so reload, back/forward and shared links keep them.
  const [searchParams, setSearchParams] = useSearchParams();
  const search = searchParams.get("q") || "";
  const categoryId = searchParams.get("categoryId") || "";
  const cityId = searchParams.get("cityId") || "";
  const pageNumber = Math.max(1, Number(searchParams.get("page")) || 1);

  const [newsResult, setNewsResult] = useState(null);
  const [categories, setCategories] = useState([]);
  const [cities, setCities] = useState([]);
  const [featuredNews, setFeaturedNews] = useState([]);
  const [popularNews, setPopularNews] = useState([]);
  const [searchInput, setSearchInput] = useState(search);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    setSearchInput(search);
  }, [search]);

  // Changing a filter goes back to page 1; passing "page" explicitly keeps it.
  const updateParams = (changes) => {
    const next = new URLSearchParams(searchParams);

    Object.entries(changes).forEach(([key, value]) => {
      if (value === "" || value === null || value === undefined) {
        next.delete(key);
      } else {
        next.set(key, String(value));
      }
    });

    if (!("page" in changes)) {
      next.delete("page");
    }

    setSearchParams(next);
  };

  useEffect(() => {
    getAllCategories()
      .then((res) => {
        if (res.isSuccess) setCategories(res.data);
      })
      .catch(() => {
      });

    getAllCities()
      .then((res) => {
        if (res.isSuccess) setCities(res.data);
      })
      .catch(() => {
      });

    getFeaturedNews(4)
      .then((res) => {
        if (res.isSuccess) setFeaturedNews(res.data);
      })
      .catch(() => {
      });

    getPopularNews(5)
      .then((res) => {
        if (res.isSuccess) setPopularNews(res.data);
      })
      .catch(() => {
      });
  }, []);

  useEffect(() => {
    let isCurrent = true;

    setIsLoading(true);
    setError(null);

    getPagedNews({
      pageNumber,
      pageSize: PAGE_SIZE,
      categoryId: categoryId || undefined,
      cityId: cityId || undefined,
      search: search || undefined,
    })
      .then((res) => {
        if (!isCurrent) return;
        if (res.isSuccess) {
          setNewsResult(res.data);
        } else {
          setError(res.message || "دریافت اخبار با خطا مواجه شد.");
        }
      })
      .catch((err) => {
        if (isCurrent) setError(extractErrorMessage(err));
      })
      .finally(() => {
        if (isCurrent) setIsLoading(false);
      });

    // A slower, older response must never overwrite a newer one.
    return () => {
      isCurrent = false;
    };
  }, [pageNumber, categoryId, cityId, search]);

  const handleSearchSubmit = (e) => {
    e.preventDefault();
    updateParams({ q: searchInput.trim() });
  };

  const isDefaultView =
    !categoryId && !cityId && !search && pageNumber === 1;
  const heroItems =
    isDefaultView && newsResult?.items?.length ? newsResult.items : [];
  const heroMain = heroItems[0];
  const heroSide = heroItems.slice(1, 5);
  const tickerItems = heroItems.slice(0, 6);
  const listItems = isDefaultView ? heroItems.slice(5) : newsResult?.items;

  return (
    <div className="home-page">
      {tickerItems.length > 0 && (
        <div className="ticker">
          <span className="ticker__label">تازه‌ترین</span>
          <div className="ticker__track">
            {tickerItems.map((news) => (
              <Link key={news.id} to={`/news/${news.slug}`}>
                {news.title}
              </Link>
            ))}
          </div>
        </div>
      )}

      {heroMain && (
        <div className="home-hero">
          <NewsCard news={heroMain} variant="hero" />
          {heroSide.length > 0 && (
            <div className="hero-side">
              {heroSide.map((news) => {
                const image = getNewsCoverImage(news);
                return (
                  <Link
                    key={news.id}
                    to={`/news/${news.slug}`}
                    className="hero-side__item"
                  >
                    {image && <img src={image} alt={news.title} loading="lazy" />}
                    <div>
                      <h4>{news.title}</h4>
                      <time dateTime={news.publicationDate}>
                        {new Date(news.publicationDate).toLocaleDateString(
                          "fa-IR",
                        )}
                      </time>
                    </div>
                  </Link>
                );
              })}
            </div>
          )}
        </div>
      )}

      {featuredNews.length > 0 && (
        <section className="section featured-news">
          <div className="section__header">
            <h2 className="section__title">اخبار ویژه</h2>
          </div>
          <div className="news-grid">
            {featuredNews.map((news) => (
              <NewsCard key={news.id} news={news} badge="ویژه" />
            ))}
          </div>
        </section>
      )}

      <div className="home-layout">
        <div className="home-main">
          <div className="section__header">
            <h2 className="section__title">آخرین اخبار</h2>
          </div>

          <form className="home-filters" onSubmit={handleSearchSubmit}>
            <input
              type="search"
              placeholder="جستجو در اخبار..."
              maxLength={MAX_SEARCH_LENGTH}
              value={searchInput}
              onChange={(e) => setSearchInput(e.target.value)}
            />

            <select
              value={categoryId}
              onChange={(e) => updateParams({ categoryId: e.target.value })}
            >
              <option value="">همه دسته‌ها</option>
              {categories.map((c) => (
                <option key={c.id} value={c.id}>
                  {c.name}
                </option>
              ))}
            </select>

            <select
              value={cityId}
              onChange={(e) => updateParams({ cityId: e.target.value })}
            >
              <option value="">همه شهرها</option>
              {cities.map((c) => (
                <option key={c.id} value={c.id}>
                  {c.name}
                </option>
              ))}
            </select>

            <button type="submit">جستجو</button>
          </form>

          {isLoading && <Loading label="در حال بارگذاری اخبار..." />}

          {!isLoading && error && <ErrorMessage message={error} />}

          {!isLoading &&
            !error &&
            newsResult &&
            newsResult.items.length === 0 && (
              <p className="state-message">خبری یافت نشد.</p>
            )}

          {!isLoading && !error && newsResult && listItems?.length > 0 && (
            <div className="news-grid">
              {listItems.map((news) => (
                <NewsCard key={news.id} news={news} />
              ))}
            </div>
          )}

          {!isLoading && !error && newsResult && newsResult.totalPages > 1 && (
            <div className="pagination">
              <button
                type="button"
                disabled={!newsResult.hasPreviousPage}
                onClick={() => updateParams({ page: pageNumber - 1 })}
              >
                قبلی
              </button>
              <span>
                صفحه {newsResult.pageNumber} از {newsResult.totalPages}
              </span>
              <button
                type="button"
                disabled={!newsResult.hasNextPage}
                onClick={() => updateParams({ page: pageNumber + 1 })}
              >
                بعدی
              </button>
            </div>
          )}
        </div>

        <aside className="home-aside">
          {popularNews.length > 0 && (
            <div className="aside-widget popular-news">
              <h3 className="aside-widget__title">پربازدیدترین‌ها</h3>
              <ol className="popular-news__list">
                {popularNews.map((news) => (
                  <li key={news.id}>
                    <Link to={`/news/${news.slug}`}>{news.title}</Link>
                  </li>
                ))}
              </ol>
            </div>
          )}

          {categories.length > 0 && (
            <div className="aside-widget">
              <h3 className="aside-widget__title">دسته‌بندی‌ها</h3>
              <div className="category-chips">
                <button
                  type="button"
                  className={
                    categoryId === "" ? "category-chip active" : "category-chip"
                  }
                  onClick={() => updateParams({ categoryId: "" })}
                >
                  همه
                </button>
                {categories.map((c) => (
                  <button
                    key={c.id}
                    type="button"
                    className={
                      String(categoryId) === String(c.id)
                        ? "category-chip active"
                        : "category-chip"
                    }
                    onClick={() => updateParams({ categoryId: c.id })}
                  >
                    {c.name}
                  </button>
                ))}
              </div>
            </div>
          )}
        </aside>
      </div>
    </div>
  );
}
