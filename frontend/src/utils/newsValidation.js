// Limits that mirror the backend validators (CreateNewsDtoValidator / FileUploadLimits).
export const MAX_TITLE_LENGTH = 200;
export const MAX_CONTENT_LENGTH = 10000;
export const MAX_IMAGES_PER_NEWS = 10;
export const MAX_IMAGE_SIZE_BYTES = 2 * 1024 * 1024;
export const MAX_SEARCH_LENGTH = 100;

const ALLOWED_EXTENSIONS = [".jpg", ".jpeg", ".png", ".webp"];
const ALLOWED_TYPES = ["image/jpeg", "image/png", "image/webp"];

function getExtension(fileName) {
  const index = fileName.lastIndexOf(".");
  return index === -1 ? "" : fileName.slice(index).toLowerCase();
}

/** Returns an error message (string) or null when all files are acceptable. */
export function validateImageFiles(files) {
  if (files.length > MAX_IMAGES_PER_NEWS) {
    return `حداکثر ${MAX_IMAGES_PER_NEWS} تصویر برای هر خبر مجاز است.`;
  }

  for (const file of files) {
    if (
      !ALLOWED_EXTENSIONS.includes(getExtension(file.name)) ||
      !ALLOWED_TYPES.includes(file.type)
    ) {
      return `فرمت فایل «${file.name}» مجاز نیست. فرمت‌های مجاز: jpg، png، webp.`;
    }

    if (file.size > MAX_IMAGE_SIZE_BYTES) {
      return `حجم فایل «${file.name}» بیشتر از ۲ مگابایت است.`;
    }
  }

  return null;
}

/** Returns an error message or null. */
export function validateNewsText({ title, content }) {
  if (!title.trim()) return "عنوان خبر الزامی است.";
  if (title.trim().length > MAX_TITLE_LENGTH) {
    return `عنوان خبر نباید بیشتر از ${MAX_TITLE_LENGTH} کاراکتر باشد.`;
  }
  if (!content.trim()) return "متن خبر الزامی است.";
  if (content.trim().length > MAX_CONTENT_LENGTH) {
    return `متن خبر نباید بیشتر از ${MAX_CONTENT_LENGTH} کاراکتر باشد.`;
  }
  return null;
}
