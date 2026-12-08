using AbsenceManagementSystem.Common;
namespace AbsenceManagementSystem.Services
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using AbsenceManagementSystem.Common.ExceptionMessages;
    using AbsenceManagementSystem.Data;
    using AbsenceManagementSystem.Models;
    using AbsenceManagementSystem.Services.Contracts;
    using Microsoft.EntityFrameworkCore;
    using AbsenceManagementSystem.DTOs.Groups;

    public class GroupService : IGroupService
    {
        private readonly AbsenceDbContext _context;

        public GroupService(AbsenceDbContext context)
        {
            this._context = context;
        }

        /// <summary>
        /// Adds group to the database if it exists.
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException">If not found, it throws an exception.</exception>

        public async Task AddAsync(CreateDto groupDto)
        {
            ArgumentNullException.ThrowIfNull(groupDto);
            RecordValidation.ValidateName(groupDto.Name, 3, 20);
            RecordValidation.ValidateAge(groupDto.AgeGroup);
            groupDto.Name = groupDto.Name.Trim();

            var exists = await _context.Groups
                .AnyAsync(g => g.Name == groupDto.Name);

            if (exists)
            {
                throw new InvalidOperationException(ErrorMessage.GroupWithThisNameAlreadyExists);
            }

            var group = new Group
            {
                Name = groupDto.Name,
                AgeGroup = groupDto.AgeGroup
            };

            await _context.Groups.AddAsync(group);

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Deletes the group with its id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>boolean</returns>
        /// <exception cref="InvalidOperationException">If not found, it throws an exception.</exception>

        public async Task<bool> DeleteAsync(int id)
        {
            Group? group = await _context.Groups
                .FindAsync(id);

            if (group == null)
            {
                throw new InvalidOperationException(ErrorMessage.GroupDoesNotExist);
            }

            _context.Groups.Remove(group);

            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Gives a collection of groups, including teachers and children
        /// </summary>
        /// <returns>IEnumerable<Group></returns>

        public async Task<IEnumerable<Group>> GetAllAsync()
        {
            return await _context.Groups
                .AsNoTracking()
                .Include(c => c.Children)
                .Include(t => t.Teachers)
                .OrderBy(n => n.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Gets group with id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Group?</returns>
        /// <exception cref="InvalidOperationException">If not found by the given id, it throws an exception.</exception>

        public async Task<Group?> GetByIdAsync(int id)
        {
            Group? group = await _context.Groups
                .FindAsync(id);

            if (group == null)
            {
                throw new InvalidOperationException(ErrorMessage.GroupDoesNotExist);
            }

            return await _context.Groups
                .AsNoTracking()
                .Include(t => t.Teachers)
                .Include(c => c.Children)
                .ThenInclude(a => a.Absences)
                .FirstOrDefaultAsync(id => id.Id == group.Id);
        }

        /// <summary>
        /// Updates the group information i nthe database.
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException">If not found, it throws an exception.</exception>

        public async Task UpdateAsync(UpdateDto group)
        {
            ArgumentNullException.ThrowIfNull(group);
            RecordValidation.ValidateName(group.Name, 3, 20);
            RecordValidation.ValidateAge(group.AgeGroup);

            Group? existingGroup = await _context.Groups
                    .FindAsync(group.Id);

            if (existingGroup == null)
            {
                throw new InvalidOperationException(ErrorMessage.GroupDoesNotExist);
            }

            group.Name = group.Name.Trim();

            if (await _context.Groups.AnyAsync(g => g.Id != group.Id && g.Name == group.Name))
            {
                throw new InvalidOperationException(ErrorMessage.GroupWithThisNameAlreadyExists);
            }

            existingGroup.Name = group.Name;
            existingGroup.AgeGroup = group.AgeGroup;

            await _context.SaveChangesAsync();
        }
    }
}

