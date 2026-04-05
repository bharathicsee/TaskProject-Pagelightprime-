using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using TaskProject.Models;

namespace TaskProject.Controllers
{
    public class UserController : Controller
    {
        private readonly IConfiguration _config;

        public UserController(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult Index()
        {
            List<UserViewModel> list = new List<UserViewModel>();

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            using (SqlCommand cmd = new SqlCommand("GetUserDetails", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", DBNull.Value);

                SqlParameter statusParam = new SqlParameter("@Status", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(statusParam);

                SqlParameter messageParam = new SqlParameter("@Massage", SqlDbType.NVarChar, 100)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(messageParam);

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new UserViewModel
                        {
                            UserId = Convert.ToInt32(reader["UserId"]),
                            UserName = reader["UserName"].ToString(),
                            Country = reader["Country"].ToString(),
                            State = reader["State"].ToString(),
                            District = reader["District"].ToString()
                        });
                    }
                }

                ViewBag.Status = Convert.ToBoolean(statusParam.Value);
                ViewBag.Message = messageParam.Value?.ToString();
            }

            return View(list);
        }

         
        public IActionResult Add1()
        {
            var model = new UserFormModel();
            model.Countries = GetDropdown("Country", null);
            return View(model);
        }

        
        [HttpPost]
        public IActionResult Add1(UserFormModel model, string actionType)
        {
            model.Countries = GetDropdown("Country", null);

            if (model.CountryId > 0)
                model.States = GetDropdown("State", model.CountryId);

            if (model.StateId > 0)
                model.Districts = GetDropdown("District", model.StateId);

            if (actionType == "Save")
            {
                using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))


                using (SqlCommand cmd = new SqlCommand("InsertUserDetails", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@UserName", model.UserName ?? "");
                    cmd.Parameters.AddWithValue("@CountryId", model.CountryId);
                    cmd.Parameters.AddWithValue("@StateId", model.StateId);
                    cmd.Parameters.AddWithValue("@DistrictId", model.DistrictId);

                    SqlParameter statusParam = new SqlParameter("@Status", SqlDbType.Bit)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(statusParam);

                    SqlParameter msgParam = new SqlParameter("@Massage", SqlDbType.NVarChar, 100)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(msgParam);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    ViewBag.Status = Convert.ToBoolean(statusParam.Value);
                    ViewBag.Message = msgParam.Value?.ToString();
                }

               
                return RedirectToAction("Index");
            }

            return View(model);
        }

         
        private List<SelectListItem> GetDropdown(string type, int? id)
        {
            var list = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            using (SqlCommand cmd = new SqlCommand("DD_GetMasterDetails", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ModuleId", (object)id ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MaduleName", type);
                SqlParameter statusParam = new SqlParameter("@Status", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(statusParam);

                SqlParameter messageParam = new SqlParameter("@Massage", SqlDbType.NVarChar, 100)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(messageParam);
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new SelectListItem
                        {
                            Value = reader["Id"].ToString(),
                            Text = reader["Name"].ToString()
                        });
                    }
                }
            }

            return list;
        }

        public IActionResult Edit(int id)
        {
            UserFormModel model = new UserFormModel();

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            using (SqlCommand cmd = new SqlCommand("GetUserDetails", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", id);
                SqlParameter statusParam = new SqlParameter("@Status", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(statusParam);

                SqlParameter messageParam = new SqlParameter("@Massage", SqlDbType.NVarChar, 100)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(messageParam);
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        model.UserId = id;
                        model.UserName = reader["UserName"].ToString();
                        model.CountryId = Convert.ToInt32(reader["CountryId"]);
                        model.StateId = Convert.ToInt32(reader["StateId"]);
                        model.DistrictId = Convert.ToInt32(reader["DistrictId"]);
                    }
                }
            }

            model.Countries = GetDropdown("Country", null);
            model.States = model.CountryId > 0 ? GetDropdown("State", model.CountryId) : new List<SelectListItem>();
            model.Districts = model.StateId > 0 ? GetDropdown("District", model.StateId) : new List<SelectListItem>();

            return View("Edit", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UserFormModel model)
        {
             
            model.Countries = GetDropdown("Country", null);

            if (model.CountryId > 0)
                model.States = GetDropdown("State", model.CountryId);
            else
                model.States = new List<SelectListItem>();

            if (model.StateId > 0)
                model.Districts = GetDropdown("District", model.StateId);
            else
                model.Districts = new List<SelectListItem>();

             
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            using (SqlCommand cmd = new SqlCommand("USP_UpdateUserDetails", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", model.UserId);
                cmd.Parameters.AddWithValue("@UserName", model.UserName ?? "");
                cmd.Parameters.AddWithValue("@CountryId", model.CountryId);
                cmd.Parameters.AddWithValue("@StateId", model.StateId);
                cmd.Parameters.AddWithValue("@DistrictId", model.DistrictId);

                SqlParameter statusParam = new SqlParameter("@Status", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(statusParam);

                SqlParameter msgParam = new SqlParameter("@Massage", SqlDbType.NVarChar, 100)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(msgParam);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }




        [HttpPost]
        public IActionResult Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            using (SqlCommand cmd = new SqlCommand("USP_DeleteUserDetails", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", id);

                SqlParameter statusParam = new SqlParameter("@Status", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(statusParam);

                SqlParameter messageParam = new SqlParameter("@Massage", SqlDbType.NVarChar, 100)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(messageParam);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
        [HttpGet]
        public JsonResult GetStates(int countryId)
        {
            var data = GetDropdown("State", countryId);

            return Json(data.Select(x => new {
                value = x.Value,
                text = x.Text
            }));
        }
        [HttpGet]
        public JsonResult GetDistricts(int stateId)
        {
            var data = GetDropdown("District", stateId);

            return Json(data.Select(x => new {
                value = x.Value,
                text = x.Text
            }));
        }
    }
}