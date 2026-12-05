import AdminLookupPage from "./AdminLookupPage";
import {
  createCity,
  deleteCity,
  getAllCities,
  updateCity,
} from "../../api/cityApi";

// Module-level constant: AdminLookupPage uses it as an effect dependency.
const api = {
  getAll: getAllCities,
  create: createCity,
  update: updateCity,
  remove: deleteCity,
};

export default function AdminCities() {
  return (
    <AdminLookupPage
      title="مدیریت شهرها"
      description="افزودن، ویرایش و حذف شهرهای خبری."
      entityLabel="شهر"
      api={api}
      slugRequired={false}
    />
  );
}
