import { useEffect } from "react";

const DEFAULT_TITLE = "پورتال خبری";
const DEFAULT_DESCRIPTION = "آخرین اخبار از دسته‌بندی‌ها و شهرهای مختلف";

function setMetaTag(name, content, attr = "name") {
  if (!content) return;
  let tag = document.querySelector(`meta[${attr}="${name}"]`);
  if (!tag) {
    tag = document.createElement("meta");
    tag.setAttribute(attr, name);
    document.head.appendChild(tag);
  }
  tag.setAttribute("content", content);
}

function removeMetaTag(name, attr = "name") {
  document.querySelector(`meta[${attr}="${name}"]`)?.remove();
}

export function useSeo({ title, description, image } = {}) {
  useEffect(() => {
    document.title = title ? `${title} | پورتال خبری` : DEFAULT_TITLE;

    setMetaTag("description", description || DEFAULT_DESCRIPTION);
    setMetaTag("og:title", title || DEFAULT_TITLE, "property");
    setMetaTag(
      "og:description",
      description || DEFAULT_DESCRIPTION,
      "property",
    );
    if (image) {
      setMetaTag("og:image", image, "property");
    } else {
      removeMetaTag("og:image", "property");
    }

    return () => {
      // Do not leave the previous page's tags behind.
      document.title = DEFAULT_TITLE;
      setMetaTag("description", DEFAULT_DESCRIPTION);
      setMetaTag("og:title", DEFAULT_TITLE, "property");
      setMetaTag("og:description", DEFAULT_DESCRIPTION, "property");
      removeMetaTag("og:image", "property");
    };
  }, [title, description, image]);
}
