import AdminLookupPage from "./AdminLookupPage";
import {
  createCategory,
  deleteCategory,
  getAllCategories,
  updateCategory,
} from "../../api/categoryApi";

// Module-level constant: AdminLookupPage uses it as an effect dependency.
const api = {
  getAll: getAllCategories,
  create: createCategory,
  update: updateCategory,
  remove: deleteCategory,
};

export default function AdminCategories() {
  return (
    <AdminLookupPage
      title="مدیریت دسته‌بندی‌ها"
      description="افزودن، ویرایش و حذف دسته‌بندی‌های خبری."
      entityLabel="دسته‌بندی"
      api={api}
      slugRequired={false}
    />
  );
}
