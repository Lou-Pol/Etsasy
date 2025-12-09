using Etsasy.DTOs;
using Etsasy.EnumExtensions;
using Etsasy.Enums;
using Etsasy.Service;
using Etsasy.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Etsasy.Controllers
{
    //TODO tout refaire pour faire en fonction de la base

    [Route("api/TodoItemsController")]
    [ApiController]
    public class TodoItemsController : ControllerBase
    {
        [HttpPut("users/{userId}/products/{productId}")]
        //TODO changer la table ajouter le lien au user
        //(un produit est créé par un user les produits doivent avoir l'id de son user créateur)

        //TODO Changer pour modifier si ça appartient à l'utilisateur uniquement
        public async Task<IActionResult> PutProduit( long productId, ProduitsDTO produitModif)
        {
            if (productId != produitModif.Id)
            {
                return BadRequest();
            }

            (int res, ProduitsDTO produit) = await Service.ServiceWrapper.UpdateProduit(1, productId, produitModif);

            if (res != 1)
            {
                return Problem();
            }
            return Ok(produit);
        }
        [HttpGet]
        //TODO changer la table ajouter le lien au user
        //(un produit est créé par un user les produits doivent avoir l'id de son user créateur)
        public async Task<IActionResult> GetProduits(long userId, long productId, ProduitsDTO todoDTO)
        {
            if (productId != todoDTO.Id)
            {
                return BadRequest();
            }

            (int res, ProduitsDTO produit) = await Service.ServiceWrapper.UpdateProduit(userId, productId, todoDTO );

            if (res != 1)
            {
                return Problem();
            }
            return Ok(res.ToString());
        }
        
       
    }
}

//post :  return CreatedAtAction(
//nameof(GetById),
//        new { id = id },
//        produit
//    ); // 201 + JSON

// get ou autre truc qui a besoin d'n return : return Ok(item); // 200 + JSON