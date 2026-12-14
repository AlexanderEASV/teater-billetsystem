import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Pladskort } from './pladskort';

describe('Pladskort', () => {
  let component: Pladskort;
  let fixture: ComponentFixture<Pladskort>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Pladskort],
    }).compileComponents();

    fixture = TestBed.createComponent(Pladskort);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
