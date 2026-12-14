import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Forestillinger } from './forestillinger';

describe('Forestillinger', () => {
  let component: Forestillinger;
  let fixture: ComponentFixture<Forestillinger>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Forestillinger],
    }).compileComponents();

    fixture = TestBed.createComponent(Forestillinger);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
