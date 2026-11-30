import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { UserAccount } from '../../model/user';
import { AuthService } from '../../services/auth';
import { UserService } from '../../services/user';
import { administrator, createAuthDouble } from '../../testing/auth-double';
import { AdminUsers } from './admin-users';

const accounts: UserAccount[] = [
  {
    id: administrator.id,
    name: administrator.fullName,
    email: 'admin@recipehub.local',
    username: 'admin',
    role: 'Admin',
    isBlocked: false,
  },
  {
    id: 4,
    name: 'Temp Delete',
    email: 'temp.delete@recipehub.local',
    username: 'tempdelete',
    role: 'User',
    isBlocked: false,
  },
];

describe('AdminUsers', () => {
  async function setup() {
    const usersApi = {
      getAll: vi.fn().mockReturnValue(of(accounts)),
      setBlocked: vi.fn().mockReturnValue(of(undefined)),
      delete: vi.fn().mockReturnValue(of(undefined)),
    };
    await TestBed.configureTestingModule({
      imports: [AdminUsers],
      providers: [
        { provide: AuthService, useValue: createAuthDouble(administrator) },
        { provide: UserService, useValue: usersApi },
      ],
    }).compileComponents();

    const fixture = TestBed.createComponent(AdminUsers);
    fixture.detectChanges();
    return { fixture, usersApi };
  }

  it('lists accounts and does not offer to delete the signed-in administrator', async () => {
    const { fixture } = await setup();
    const rows = [...fixture.nativeElement.querySelectorAll('tbody tr')] as HTMLTableRowElement[];

    expect(rows[0].textContent).toContain('Admin User');
    expect(rows[0].textContent).not.toContain('Delete');
    expect(rows[1].textContent).toContain('Temp Delete');
    expect(rows[1].textContent).toContain('Delete');
  });

  it('blocks another account', async () => {
    const { fixture, usersApi } = await setup();
    const block = [...fixture.nativeElement.querySelectorAll('button')].find((element) =>
      (element.textContent ?? '').includes('Block'),
    ) as HTMLButtonElement;

    block.click();

    expect(usersApi.setBlocked).toHaveBeenCalledWith(4, true);
  });

  it('deletes another account after confirmation', async () => {
    const { fixture, usersApi } = await setup();
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    const remove = [...fixture.nativeElement.querySelectorAll('button')].find((element) =>
      (element.textContent ?? '').includes('Delete'),
    ) as HTMLButtonElement;

    remove.click();

    expect(usersApi.delete).toHaveBeenCalledWith(4);
    expect(usersApi.getAll).toHaveBeenCalledTimes(2);
  });

  it('leaves the account in place when deletion is cancelled', async () => {
    const { fixture, usersApi } = await setup();
    vi.spyOn(window, 'confirm').mockReturnValue(false);

    fixture.componentInstance.remove(accounts[1]);

    expect(usersApi.delete).not.toHaveBeenCalled();
  });
});
