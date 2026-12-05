import AdminLookupPage from "./AdminLookupPage";
import {
  createTag,
  deleteTag,
  getAllTags,
  updateTag,
} from "../../api/tagsApi";

// Module-level constant: AdminLookupPage uses it as an effect dependency.
const api = {
  getAll: getAllTags,
  create: createTag,
  update: updateTag,
  remove: deleteTag,
};

export default function AdminTags() {
  return (
    <AdminLookupPage
      title="مدیریت برچسب‌ها"
      description="افزودن، ویرایش و حذف برچسب‌های خبری."
      entityLabel="برچسب"
      api={api}
      slugRequired={true}
    />
  );
}
