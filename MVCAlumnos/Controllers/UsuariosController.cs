using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCAlumnos.Models.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCAlumnos.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsuariosController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsuariosController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: /Usuarios
        public async Task<IActionResult> Index()
        {
            var usuarios = await _userManager.Users.ToListAsync();
            var listaUsuariosVM = new List<UsuarioConRolViewModel>();

            foreach (var user in usuarios)
            {
                var roles = await _userManager.GetRolesAsync(user);
                listaUsuariosVM.Add(new UsuarioConRolViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    Rol = roles.Count > 0 ? roles[0] : "Sin Rol"
                });
            }

            return View(listaUsuariosVM);
        }

        // GET: /Usuarios/Create
        public async Task<IActionResult> Create()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            ViewData["Roles"] = new SelectList(roles, "Name", "Name");
            return View();
        }

        // POST: /Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegistroUsuarioViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser { UserName = model.Email, Email = model.Email, EmailConfirmed = true };
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, model.Rol);
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            var roles = await _roleManager.Roles.ToListAsync();
            ViewData["Roles"] = new SelectList(roles, "Name", "Name", model.Rol);
            return View(model);
        }

        // NUEVO: GET: /Usuarios/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);

            var model = new EditarUsuarioViewModel
            {
                Id = user.Id,
                Email = user.Email,
                Rol = roles.FirstOrDefault()
            };

            var allRoles = await _roleManager.Roles.ToListAsync();
            ViewData["Roles"] = new SelectList(allRoles, "Name", "Name", model.Rol);

            return View(model);
        }

        // NUEVO: POST: /Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, EditarUsuarioViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null) return NotFound();

                // Actualizar correo
                user.Email = model.Email;
                user.UserName = model.Email; // En Identity, UserName y Email suelen ser el mismo
                await _userManager.UpdateAsync(user);

                // Actualizar Rol
                var rolesActuales = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, rolesActuales); // Quitamos roles viejos
                await _userManager.AddToRoleAsync(user, model.Rol); // Asignamos rol nuevo

                return RedirectToAction(nameof(Index));
            }

            var allRoles = await _roleManager.Roles.ToListAsync();
            ViewData["Roles"] = new SelectList(allRoles, "Name", "Name", model.Rol);
            return View(model);
        }

        // NUEVO: GET: /Usuarios/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);
            var model = new UsuarioConRolViewModel
            {
                Id = user.Id,
                Email = user.Email,
                Rol = roles.FirstOrDefault()
            };

            return View(model);
        }

        // NUEVO: POST: /Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}