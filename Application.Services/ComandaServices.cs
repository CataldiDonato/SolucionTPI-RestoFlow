using Data;
using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Model;

namespace Application.Services
{
    internal class ComandaServices : IComandaServices
    {
        private readonly IComandaRepository _comandaRepository;

        public ComandaServices(IComandaRepository comandaRepository)
        {
            _comandaRepository = comandaRepository;
        }

        public async Task<IEnumerable<ComandaDTO>> GetAllAsync() 
        {
            var comanda = await _comandaRepository.GetAllAsync();
            return comanda.Select(c => new ComandaDTO
            {
                Id = c.Id,
                IdMesa = c.MesaId,
                IdMozo = c.MozoId,
                Fecha = c.Fecha,
                //Total = c.total - Hay que crearla cuando tengamos detalle comanda
            });
        }
        public async Task<ComandaDTO?> GetByIdAsync(int id)
        {
            var comanda = await _comandaRepository.GetByIdAsync(id);
            if (comanda != null)
            {
                return new ComandaDTO
                {
                    Id = comanda.Id,
                    Fecha = comanda.Fecha
                };
            }
            else
            {
                return null;
            }
        }
        public async Task<ComandaDTO> CreateAsync(CrearComandaDTO dto) 
        {
            var nuevaComanda = new Comanda //Crear una nueva instancia de Comanda con los datos de CrearComandaDTO, que son los minimos necesarios para crear una comanda
            {
                MesaId = dto.IdMesa,
                MozoId = dto.IdMozo,
                Fecha = dto.Fecha
            };

            var comanda = await _comandaRepository.AddAsync(nuevaComanda);

            return new ComandaDTO
            {
                Id = comanda.Id,
                IdMesa = comanda.MesaId,
                IdMozo = comanda.MozoId,
                Fecha = comanda.Fecha
            };

        }
        public async Task<bool> UpdateAsync(int id, ComandaDTO dto) 
        {
            var comanda = await _comandaRepository.GetByIdAsync(id);
            if (comanda != null)
            {
                comanda.MesaId = dto.IdMesa;
                comanda.MozoId = dto.IdMozo;
                comanda.Fecha = dto.Fecha;

                return true;
            }
            else 
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id) 
        {
            var comanda = await _comandaRepository.GetByIdAsync(id);
            if (comanda != null)
            {
                await _comandaRepository.DeleteAsync(comanda.Id);
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
